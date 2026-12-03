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

/// <summary>HU-01.09: the platform admin sends the OWNER invitation, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed partial class SendOwnerInvitationTests : IAsyncLifetime, IDisposable
{
    private const string Signature = "public.renew_owner_invitation(uuid, text, text)";

    private static readonly Guid Admin = Guid.Parse("10000000-0000-0000-0000-000000000010"); // platform admin, no academies
    private static readonly Guid Ana = Guid.Parse("10000000-0000-0000-0000-000000000001");   // OWNER Pumas, not a platform admin

    private readonly DatabaseFixture _db;
    private readonly FakeEmailSender _emails = new();
    private readonly TenantApiFactory _baseFactory;
    private readonly WebApplicationFactory<Program> _factory;
    private Guid _tenant;
    private Guid _invitation;

    public SendOwnerInvitationTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _baseFactory = new TenantApiFactory(db.AppApiConnectionString);
        _factory = _baseFactory.WithWebHostBuilder(b => b.ConfigureTestServices(s => s.AddSingleton<IEmailSender>(_emails)));
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _invitation = await InsertInvitationAsync(_tenant);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose()
    {
        _factory.Dispose();
        _baseFactory.Dispose();
    }

    // Criterion 1.
    [Fact]
    public async Task Admin_sends_and_resends_the_invitation()
    {
        using HttpResponseMessage first = await SendAsync(Admin, _tenant);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        await _db.ExecuteAsync($"update public.tenant_invitations set expires_at = now() - interval '1 day' where id = '{_invitation}'");

        using HttpResponseMessage second = await SendAsync(Admin, _tenant);

        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        JsonElement body = await second.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(["email", "expiresAt", "id"], body.EnumerateObject().Select(p => p.Name).Order());
        Assert.Equal(_invitation, body.GetProperty("id").GetGuid());
        Assert.Equal(EmailOf(_tenant), body.GetProperty("email").GetString());
        Assert.InRange(body.GetProperty("expiresAt").GetDateTimeOffset(), DateTimeOffset.UtcNow.AddDays(6.9), DateTimeOffset.UtcNow.AddDays(7.1));
        Assert.Equal(2, _emails.Sent.Count);
        Assert.All(_emails.Sent, m => Assert.Equal(EmailOf(_tenant), m.To));
        Assert.Equal(2, _emails.Sent.Select(TokenOf).Distinct().Count());
        Assert.Equal(Hash(TokenOf(_emails.Sent[1])), await HashOfAsync(_invitation));
        Assert.Equal(1, await CountAsync($"tenant_invitations where id = '{_invitation}' and role = 'OWNER' and updated_by = '{Admin}' and expires_at between now() + interval '6 days 23 hours' and now() + interval '7 days'"));
    }

    // Criterion 2.
    [Fact]
    public async Task Only_platform_admins_can_send()
    {
        using HttpResponseMessage member = await SendAsync(Ana, _tenant);
        using HttpResponseMessage anonymous = await _factory.CreateClient().PostAsync(Url(_tenant), null);

        await AssertProblemAsync(member, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        await AssertProblemAsync(anonymous, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
        Assert.Equal("NOT_PLATFORM_ADMIN", await RenewInDatabaseAsync(Ana));
        Assert.Equal("NOT_PLATFORM_ADMIN", await _db.ScalarAsync<string>($"select result from public.renew_owner_invitation('{_tenant}', 'x', null)", _db.AppApiConnectionString));
        await AssertNothingHappenedAsync();
    }

    // Criterion 2.
    [Theory]
    [InlineData("app_api", true)]
    [InlineData("anon", false)]
    [InlineData("authenticated", false)]
    [InlineData("service_role", false)]
    public async Task Only_app_api_can_execute_the_function(string role, bool allowed) =>
        Assert.Equal(allowed, await _db.ScalarAsync<bool>($"select has_function_privilege('{role}', '{Signature}', 'execute')"));

    // Criterion 3.
    [Theory]
    [InlineData("MISSING", HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND")]
    [InlineData("update public.tenants set status = 'SUSPENDED' where id = '{0}'", HttpStatusCode.Forbidden, "TENANT_SUSPENDED")]
    [InlineData("update public.tenant_invitations set role = 'ADMIN' where tenant_id = '{0}'", HttpStatusCode.Conflict, "NO_PENDING_INVITATION")]
    [InlineData("update public.tenant_invitations set accepted_at = now() where tenant_id = '{0}'", HttpStatusCode.Conflict, "NO_PENDING_INVITATION")]
    [InlineData("update public.tenant_invitations set revoked_at = now() where tenant_id = '{0}'", HttpStatusCode.Conflict, "NO_PENDING_INVITATION")]
    public async Task Nothing_to_send(string setup, HttpStatusCode status, string code)
    {
        ArgumentNullException.ThrowIfNull(setup);
        Guid target = _tenant;
        if (setup == "MISSING")
        {
            target = Guid.NewGuid();
        }
        else
        {
            await _db.ExecuteAsync(setup.Replace("{0}", _tenant.ToString(), StringComparison.Ordinal));
        }

        using HttpResponseMessage response = await SendAsync(Admin, target);

        await AssertProblemAsync(response, status, code);
        await AssertNothingHappenedAsync();
    }

    // Criterion 4.
    [Fact]
    public async Task Nothing_is_saved_when_the_email_fails()
    {
        _emails.Fails = true;

        using HttpResponseMessage response = await SendAsync(Admin, _tenant);

        await AssertProblemAsync(response, HttpStatusCode.ServiceUnavailable, "EMAIL_NOT_SENT");
        await AssertNothingHappenedAsync();
    }

    // Criterion 5.
    [Fact]
    public async Task Sending_is_audited_without_the_token()
    {
        using HttpResponseMessage response = await SendAsync(Admin, _tenant);

        Assert.Equal(1, await CountAsync($"audit_logs where tenant_id = '{_tenant}'"));
        Assert.Equal(1, await CountAsync($"audit_logs where entity = 'tenant_invitations' and entity_id = '{_invitation}' and action = 'UPDATE' and actor_type = 'USER' and user_id = '{Admin}' and request_id is not null"));
        string changes = (await _db.ScalarAsync<string>($"select changes::text from public.audit_logs where tenant_id = '{_tenant}'"))!;
        using var json = JsonDocument.Parse(changes);
        foreach (string side in new[] { "before", "after" })
        {
            Assert.Equal(["expires_at", "token_hash"], json.RootElement.GetProperty(side).EnumerateObject().Select(p => p.Name).Order());
            Assert.Equal("[REDACTED]", json.RootElement.GetProperty(side).GetProperty("token_hash").GetString());
        }

        Assert.NotEqual(json.RootElement.GetProperty("before").GetProperty("expires_at").GetString(), json.RootElement.GetProperty("after").GetProperty("expires_at").GetString());
    }

    // Criterion 6.
    [Fact]
    public async Task Sending_gives_no_access_and_touches_nothing_else()
    {
        Guid staff = await InsertInvitationAsync(_tenant, "STAFF");
        Guid tenantB = await CreateTenantAsync();
        Guid ownerB = await InsertInvitationAsync(tenantB);

        using HttpResponseMessage response = await SendAsync(Admin, _tenant);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(staff.ToString(), await HashOfAsync(staff));
        Assert.Equal(ownerB.ToString(), await HashOfAsync(ownerB));
        using HttpResponseMessage read = await Client(Admin).GetAsync($"/api/v1/tenants/{_tenant}/invitations");
        await AssertProblemAsync(read, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        Assert.Equal(0, await _db.ScalarAsync<long>(Session(Admin) + "select count(*) from public.tenant_invitations", _db.AppApiConnectionString));
    }

    // Criterion 7: the slow email makes the second request wait for the first one.
    [Fact]
    public async Task Simultaneous_sends_leave_one_valid_link()
    {
        _emails.Delay = TimeSpan.FromMilliseconds(500);

        HttpResponseMessage[] responses = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => SendAsync(Admin, _tenant)));

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.Equal(1, await CountAsync($"tenant_invitations where tenant_id = '{_tenant}'"));
        Assert.Equal(2, _emails.Sent.Count);
        Assert.Equal(Hash(TokenOf(_emails.Sent[1])), await HashOfAsync(_invitation));
        Assert.All(responses, r => r.Dispose());
    }

    private static string Url(Guid tenant) => $"/api/v1/platform/tenants/{tenant}/owner-invitation/send";

    private static string EmailOf(Guid tenant) => $"{tenant:N}@owner.test";

    private static string TokenOf(EmailMessage message) => TokenInLink().Match(message.Text).Groups[1].Value;

    private static string Hash(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    [GeneratedRegex(@"/([A-Za-z0-9_-]{43})\s")]
    private static partial Regex TokenInLink();

    private string Session(Guid user) =>
        $"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{_tenant}'; ";

    private Task<string?> RenewInDatabaseAsync(Guid user) =>
        _db.ScalarAsync<string>(Session(user) + $"select result from public.renew_owner_invitation('{_tenant}', 'x', null)", _db.AppApiConnectionString);

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private async Task AssertNothingHappenedAsync()
    {
        Assert.Empty(_emails.Sent);
        Assert.Equal(_invitation.ToString(), await HashOfAsync(_invitation));
        Assert.Equal(0, await CountAsync($"audit_logs where tenant_id = '{_tenant}'"));
    }

    private HttpClient Client(Guid user)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return client;
    }

    private Task<HttpResponseMessage> SendAsync(Guid user, Guid tenant) => Client(user).PostAsync(Url(tenant), null);

    private async Task<long> CountAsync(string from) => await _db.ScalarAsync<long>($"select count(*) from public.{from}");

    private Task<string?> HashOfAsync(Guid invitation) => _db.ScalarAsync<string>($"select token_hash from public.tenant_invitations where id = '{invitation}'");

    private async Task<Guid> CreateTenantAsync()
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenants (id, name, slug, business_type, status) values ('{id}', 'Club', 't-{id:N}', 'ACADEMY', 'ACTIVE')");
        return id;
    }

    private async Task<Guid> InsertInvitationAsync(Guid tenant, string role = "OWNER")
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenant_invitations (id, tenant_id, email, role, token_hash, expires_at) values ('{id}', '{tenant}', '{EmailOf(tenant)}', '{role}', '{id}', now() + interval '3 days')");
        return id;
    }
}
