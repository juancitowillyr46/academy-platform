using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using AcademyPlatform.Shared.Contracts;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Integration.Tests.Tenancy;

/// <summary>HU-01.03: inviting members and listing pending invitations. The email goes to a fake sender.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed partial class InvitationTests : IAsyncLifetime, IDisposable
{
    private const string Signature = "public.member_status_by_email(text)";

    private readonly DatabaseFixture _db;
    private readonly FakeEmailSender _emails = new();
    private readonly TenantApiFactory _baseFactory;
    private readonly WebApplicationFactory<Program> _factory;
    private Guid _tenant;
    private Guid _owner;

    public InvitationTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _baseFactory = new TenantApiFactory(db.AppApiConnectionString);
        _factory = _baseFactory.WithWebHostBuilder(b => b.ConfigureTestServices(s => s.AddSingleton<IEmailSender>(_emails)));
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _owner = await CreateMemberAsync(_tenant, "OWNER");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose()
    {
        _factory.Dispose();
        _baseFactory.Dispose();
    }

    // Criterion 1.
    [Fact]
    public async Task Owner_invites_a_staff_member()
    {
        string email = NewEmail();

        using HttpResponseMessage response = await InviteAsync(_owner, _tenant, email.ToUpperInvariant());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Guid id = body.GetProperty("id").GetGuid();
        Assert.Equal($"{Url(_tenant)}/{id}", response.Headers.Location?.ToString());
        Assert.Equal(email, body.GetProperty("email").GetString());
        Assert.Equal("STAFF", body.GetProperty("role").GetString());
        Assert.Equal(4, body.EnumerateObject().Count());

        EmailMessage message = Assert.Single(_emails.Sent);
        Assert.Equal(email, message.To);
        string token = TokenOf(message);
        Assert.Equal(1, await CountAsync($"tenant_invitations where id = '{id}' and tenant_id = '{_tenant}' and email = '{email}' and role = 'STAFF' and invited_by = '{_owner}' and token_hash = '{Hash(token)}' and expires_at between now() + interval '6 days 23 hours' and now() + interval '7 days'"));
        string changes = (await _db.ScalarAsync<string>($"select changes::text from public.audit_logs where entity_id = '{id}'"))!;
        Assert.Contains("[REDACTED]", changes, StringComparison.Ordinal);
        Assert.DoesNotContain(token, changes, StringComparison.Ordinal);
        Assert.DoesNotContain(Hash(token), changes, StringComparison.Ordinal);
    }

    // HU-01.13 criterion 9: the email link opens the invitation page of the API.
    [Fact]
    public async Task Email_link_opens_the_invitation_page()
    {
        using HttpResponseMessage response = await InviteAsync(_owner, _tenant, NewEmail());
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        string token = TokenOf(Assert.Single(_emails.Sent));

        Match link = LinkInText().Match(_emails.Sent[0].Text);
        Assert.True(link.Success, _emails.Sent[0].Text);
        var url = new Uri(link.Value);
        Assert.Equal($"/invite/{token}", url.AbsolutePath);

        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage page = await client.GetAsync(new Uri(url.AbsolutePath, UriKind.Relative));
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Equal("text/html", page.Content.Headers.ContentType?.MediaType);
    }

    // Criterion 1: an admin may invite another admin.
    [Fact]
    public async Task Admin_invites_an_admin()
    {
        Guid admin = await CreateMemberAsync(_tenant, "ADMIN");
        using HttpResponseMessage response = await InviteAsync(admin, _tenant, NewEmail(), "ADMIN");
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    // Criterion 2.
    [Theory]
    [InlineData("STAFF")]
    [InlineData("VIEWER")]
    public async Task Other_roles_cannot_invite_or_list(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);

        // Invalid data on purpose: permission is checked before the data.
        using HttpResponseMessage invite = await InviteAsync(user, _tenant, "no-es-correo");
        using HttpResponseMessage list = await Client(user).GetAsync(Url(_tenant));

        await AssertProblemAsync(invite, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        await AssertProblemAsync(list, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        await AssertNothingHappenedAsync();
    }

    // Criterion 3, through the API.
    [Theory]
    [InlineData("nuevo@test.com", "OWNER")]
    [InlineData("nuevo@test.com", "COACH")]
    [InlineData("no-es-correo", "STAFF")]
    [InlineData("a@test.com\r\nBcc: b@test.com", "STAFF")]
    public async Task Invalid_data_is_rejected(string email, string role)
    {
        using HttpResponseMessage response = await InviteAsync(_owner, _tenant, email, role);

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
        await AssertNothingHappenedAsync();
    }

    // Criterion 4.
    [Theory]
    [InlineData("ACTIVE", "ALREADY_MEMBER")]
    [InlineData("DISABLED", "MEMBER_DISABLED")]
    public async Task Existing_member_is_not_invited(string status, string code)
    {
        Guid member = await CreateMemberAsync(_tenant, "STAFF", status);

        using HttpResponseMessage response = await InviteAsync(_owner, _tenant, EmailOf(member).ToUpperInvariant());

        await AssertProblemAsync(response, HttpStatusCode.Conflict, code);
        await AssertNothingHappenedAsync();
    }

    // Criterion 5.
    [Fact]
    public async Task Inviting_again_renews_the_same_invitation()
    {
        string email = NewEmail();
        Guid ownerInvitation = await InsertInvitationAsync(_tenant, email, "OWNER");
        using HttpResponseMessage first = await InviteAsync(_owner, _tenant, email);
        Guid id = await IdOfAsync(first);
        await _db.ExecuteAsync($"update public.tenant_invitations set expires_at = now() - interval '1 day' where id = '{id}'");

        using HttpResponseMessage second = await InviteAsync(_owner, _tenant, email, "VIEWER");

        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(id, await IdOfAsync(second));
        string[] hashes = [.. _emails.Sent.Select(m => Hash(TokenOf(m)))];
        Assert.Equal(2, hashes.Distinct().Count());
        Assert.Equal(1, await CountAsync($"tenant_invitations where id = '{id}' and role = 'VIEWER' and token_hash = '{hashes[1]}' and expires_at > now() + interval '6 days'"));
        Assert.Equal(0, await CountAsync($"tenant_invitations where token_hash = '{hashes[0]}'"));
        Assert.Equal(1, await CountAsync($"tenant_invitations where id = '{ownerInvitation}' and role = 'OWNER' and token_hash = '{ownerInvitation}'"));
    }

    // Criterion 5: the slow email keeps both requests inside their transactions at the same time.
    [Fact]
    public async Task Simultaneous_invitations_leave_only_one()
    {
        string email = NewEmail();
        _emails.Delay = TimeSpan.FromMilliseconds(500);

        HttpResponseMessage[] responses = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => InviteAsync(_owner, _tenant, email)));

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.Created, r.StatusCode));
        Assert.Equal(1, await CountAsync($"tenant_invitations where tenant_id = '{_tenant}' and email = '{email}'"));
        string valid = (await _db.ScalarAsync<string>($"select token_hash from public.tenant_invitations where tenant_id = '{_tenant}' and email = '{email}'"))!;
        Assert.Equal(valid, Hash(TokenOf(_emails.Sent[^1])));
        Assert.All(responses, r => r.Dispose());
    }

    // Criterion 6.
    [Fact]
    public async Task Nothing_is_saved_when_the_email_fails()
    {
        string email = NewEmail();
        using HttpResponseMessage ok = await InviteAsync(_owner, _tenant, email);
        string hash = Hash(TokenOf(Assert.Single(_emails.Sent)));
        long logs = await CountAsync($"audit_logs where tenant_id = '{_tenant}'");
        _emails.Fails = true;

        using HttpResponseMessage renewal = await InviteAsync(_owner, _tenant, email, "ADMIN");
        using HttpResponseMessage creation = await InviteAsync(_owner, _tenant, NewEmail());

        await AssertProblemAsync(renewal, HttpStatusCode.ServiceUnavailable, "EMAIL_NOT_SENT");
        await AssertProblemAsync(creation, HttpStatusCode.ServiceUnavailable, "EMAIL_NOT_SENT");
        Assert.Equal(1, await CountAsync($"tenant_invitations where tenant_id = '{_tenant}'"));
        Assert.Equal(1, await CountAsync($"tenant_invitations where tenant_id = '{_tenant}' and role = 'STAFF' and token_hash = '{hash}'"));
        Assert.Equal(logs, await CountAsync($"audit_logs where tenant_id = '{_tenant}'"));
    }

    // Criterion 7.
    [Fact]
    public async Task Owner_and_admin_list_only_pending_invitations()
    {
        Guid older = await InsertInvitationAsync(_tenant, NewEmail(), "STAFF", days: 2);
        Guid newer = await InsertInvitationAsync(_tenant, NewEmail(), "ADMIN", days: 5);
        await InsertInvitationAsync(_tenant, NewEmail(), "STAFF", days: -1);
        foreach (string column in new[] { "accepted_at", "revoked_at" })
        {
            Guid closed = await InsertInvitationAsync(_tenant, NewEmail(), "STAFF");
            await _db.ExecuteAsync($"update public.tenant_invitations set {column} = now() where id = '{closed}'");
        }

        foreach (Guid user in new[] { _owner, await CreateMemberAsync(_tenant, "ADMIN") })
        {
            JsonElement list = await ListAsync(user, "?status=PENDING&pageSize=1");
            Assert.Equal(2, list.GetProperty("totalCount").GetInt32());
            Assert.Equal(2, list.GetProperty("totalPages").GetInt32());
            JsonElement item = Assert.Single(list.GetProperty("items").EnumerateArray());
            Assert.Equal(newer, item.GetProperty("id").GetGuid());
            Assert.Equal(["email", "expiresAt", "id", "role"], item.EnumerateObject().Select(p => p.Name).Order());
            Assert.Equal(older, (await ListAsync(user, "?page=2&pageSize=1")).GetProperty("items")[0].GetProperty("id").GetGuid());
            Assert.Empty((await ListAsync(user, "?page=2147483647")).GetProperty("items").EnumerateArray());
        }

        using HttpResponseMessage invalid = await Client(_owner).GetAsync(Url(_tenant) + "?status=ACCEPTED");
        await AssertProblemAsync(invalid, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
    }

    // Criterion 8.
    [Fact]
    public async Task Academy_a_cannot_read_or_write_invitations_of_b()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid memberB = await CreateMemberAsync(tenantB, "STAFF");
        string invitedInB = NewEmail();
        Guid invitationB = await InsertInvitationAsync(tenantB, invitedInB, "STAFF");

        using HttpResponseMessage invite = await InviteAsync(_owner, tenantB, NewEmail());
        using HttpResponseMessage list = await Client(_owner).GetAsync(Url(tenantB));
        await AssertProblemAsync(invite, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        await AssertProblemAsync(list, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        Assert.Equal(1, await CountAsync($"tenant_invitations where tenant_id = '{tenantB}'"));
        Assert.Empty((await ListAsync(_owner, "")).GetProperty("items").EnumerateArray());

        // A member or an invitee of B is just a new email for A.
        using HttpResponseMessage member = await InviteAsync(_owner, _tenant, EmailOf(memberB));
        using HttpResponseMessage invited = await InviteAsync(_owner, _tenant, invitedInB);
        Assert.Equal(HttpStatusCode.Created, member.StatusCode);
        Assert.Equal(HttpStatusCode.Created, invited.StatusCode);
        Assert.Equal(1, await CountAsync($"tenant_invitations where tenant_id = '{tenantB}' and id = '{invitationB}' and token_hash = '{invitationB}'"));
    }

    // Criterion 8: the function answers only to OWNER and ADMIN, about the academy of the session.
    [Fact]
    public async Task Member_lookup_is_limited_to_the_session()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid memberB = await CreateMemberAsync(tenantB, "STAFF");
        Guid staff = await CreateMemberAsync(_tenant, "STAFF");

        Assert.Equal("ACTIVE", await LookupAsync(_owner, _tenant, EmailOf(staff)));
        Assert.Null(await LookupAsync(_owner, _tenant, EmailOf(memberB)));
        Assert.Null(await LookupAsync(_owner, tenantB, EmailOf(memberB)));
        Assert.Null(await LookupAsync(staff, _tenant, EmailOf(staff)));
        Assert.Null(await _db.ScalarAsync<string>($"select public.member_status_by_email('{EmailOf(staff)}')", _db.AppApiConnectionString));
    }

    // Criterion 8.
    [Theory]
    [InlineData("app_api", true)]
    [InlineData("anon", false)]
    [InlineData("authenticated", false)]
    [InlineData("service_role", false)]
    public async Task Only_app_api_can_execute_the_lookup(string role, bool allowed) =>
        Assert.Equal(allowed, await _db.ScalarAsync<bool>($"select has_function_privilege('{role}', '{Signature}', 'execute')"));

    private Task<string?> LookupAsync(Guid user, Guid tenant, string email) =>
        _db.ScalarAsync<string>($"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{tenant}'; select public.member_status_by_email('{email}')", _db.AppApiConnectionString);

    private static string Url(Guid tenant) => $"/api/v1/tenants/{tenant}/invitations";

    private static string NewEmail() => $"{Guid.NewGuid():N}@invite.test";

    private static string EmailOf(Guid user) => $"{user:N}@member.test";

    private static string TokenOf(EmailMessage message) => TokenInLink().Match(message.Text).Groups[1].Value;

    private static string Hash(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    [GeneratedRegex(@"/([A-Za-z0-9_-]{43})\s")]
    private static partial Regex TokenInLink();

    [GeneratedRegex(@"https?://\S+")]
    private static partial Regex LinkInText();

    private static async Task<Guid> IdOfAsync(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private async Task AssertNothingHappenedAsync()
    {
        Assert.Empty(_emails.Sent);
        Assert.Equal(0, await CountAsync($"tenant_invitations where tenant_id = '{_tenant}'"));
    }

    private HttpClient Client(Guid user)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return client;
    }

    private Task<HttpResponseMessage> InviteAsync(Guid user, Guid tenant, string email, string role = "STAFF") =>
        Client(user).PostAsJsonAsync(Url(tenant), new { email, role });

    private async Task<JsonElement> ListAsync(Guid user, string query)
    {
        using HttpResponseMessage response = await Client(user).GetAsync(Url(_tenant) + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private async Task<long> CountAsync(string from) => await _db.ScalarAsync<long>($"select count(*) from public.{from}");

    private async Task<Guid> CreateTenantAsync()
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenants (id, name, slug, business_type, status) values ('{id}', 'Club', 't-{id:N}', 'ACADEMY', 'ACTIVE')");
        return id;
    }

    private async Task<Guid> CreateMemberAsync(Guid tenant, string role, string status = "ACTIVE")
    {
        var user = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into auth.users (id, email) values ('{user}', '{EmailOf(user)}'); insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', '{status}')");
        return user;
    }

    private async Task<Guid> InsertInvitationAsync(Guid tenant, string email, string role, int days = 3)
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenant_invitations (id, tenant_id, email, role, token_hash, expires_at) values ('{id}', '{tenant}', '{email}', '{role}', '{id}', now() + interval '{days} days')");
        return id;
    }
}
