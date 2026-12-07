using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AcademyPlatform.Shared.Contracts;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Integration.Tests.Tenancy;

/// <summary>HU-01.06: revoking a pending invitation, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class RevokeInvitationTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly FakeEmailSender _emails = new();
    private readonly TenantApiFactory _baseFactory;
    private readonly WebApplicationFactory<Program> _factory;
    private Guid _tenant;
    private Guid _owner;

    public RevokeInvitationTests(DatabaseFixture db)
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
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    public async Task Owner_and_admin_revoke_a_pending_invitation(string role)
    {
        Guid user = role == "OWNER" ? _owner : await CreateMemberAsync(_tenant, role);
        Guid invitation = await InsertInvitationAsync(_tenant, NewEmail(), "STAFF");

        using HttpResponseMessage response = await RevokeAsync(user, _tenant, invitation);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(["id", "revokedAt"], body.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(invitation, body.GetProperty("id").GetGuid());
        Assert.Equal(1, await CountAsync($"tenant_invitations where id = '{invitation}' and revoked_at is not null and accepted_at is null"));
        using HttpResponseMessage list = await Client(_owner).GetAsync($"{Url(_tenant)}?status=PENDING");
        JsonElement pending = await list.Content.ReadFromJsonAsync<JsonElement>();
        Assert.DoesNotContain(invitation, pending.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("id").GetGuid()));
    }

    // Criterion 2.
    [Fact]
    public async Task A_revoked_invitation_cannot_be_accepted()
    {
        var invited = Guid.CreateVersion7();
        string email = $"{invited:N}@invited.test";
        await _db.ExecuteAsync($"insert into auth.users (id, email, email_confirmed_at) values ('{invited}', '{email}', now())");
        const string token = "revoked-token";
        Guid invitation = await InsertInvitationAsync(_tenant, email, "STAFF", Hash(token));
        (await RevokeAsync(_owner, _tenant, invitation)).EnsureSuccessStatusCode();

        using HttpResponseMessage response = await Client(invited).PostAsync(new Uri($"/api/v1/invitations/{token}/accept", UriKind.Relative), null);

        await AssertProblemAsync(response, HttpStatusCode.Gone, "INVITATION_EXPIRED"); // the same answer as an unknown token (HU-01.04)
        Assert.Equal(0, await CountAsync($"tenant_members where tenant_id = '{_tenant}' and user_id = '{invited}'"));
    }

    // Criterion 3.
    [Theory]
    [InlineData("accepted_at = now()")]
    [InlineData("revoked_at = now() - interval '1 day'")]
    public async Task Only_pending_invitations_are_revoked(string change)
    {
        Guid invitation = await InsertInvitationAsync(_tenant, NewEmail(), "STAFF");
        await _db.ExecuteAsync($"update public.tenant_invitations set {change} where id = '{invitation}'");
        string before = await RowAsync(invitation);

        using HttpResponseMessage response = await RevokeAsync(_owner, _tenant, invitation);

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "INVITATION_NOT_PENDING");
        Assert.Equal(before, await RowAsync(invitation));
    }

    // Criterion 4: the role, in the API and in the database.
    [Theory]
    [InlineData("STAFF")]
    [InlineData("VIEWER")]
    public async Task Staff_and_viewer_cannot_revoke(string role)
    {
        Guid other = await CreateMemberAsync(_tenant, role);
        Guid invitation = await InsertInvitationAsync(_tenant, NewEmail(), "STAFF");

        using HttpResponseMessage response = await RevokeAsync(other, _tenant, invitation);

        await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        Assert.Equal(0, await SqlAsync(other, $"with u as (update public.tenant_invitations set revoked_at = now() where id = '{invitation}' returning 1) select count(*) from u"));
        Assert.Equal(1, await CountAsync($"tenant_invitations where id = '{invitation}' and revoked_at is null"));
    }

    // Criterion 4: A cannot read or write B.
    [Fact]
    public async Task Another_academys_invitation_is_not_found()
    {
        Guid tenantB = await CreateTenantAsync();
        await CreateMemberAsync(tenantB, "OWNER");
        Guid invitationB = await InsertInvitationAsync(tenantB, NewEmail(), "STAFF");

        using HttpResponseMessage fromA = await RevokeAsync(_owner, _tenant, invitationB);
        using HttpResponseMessage routeB = await RevokeAsync(_owner, tenantB, invitationB);

        await AssertProblemAsync(fromA, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        await AssertProblemAsync(routeB, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        Assert.Equal(0, await SqlAsync(_owner, $"with u as (update public.tenant_invitations set revoked_at = now() where id = '{invitationB}' returning 1) select count(*) from u"));
        Assert.Equal(1, await CountAsync($"tenant_invitations where id = '{invitationB}' and revoked_at is null"));
    }

    // Criterion 5.
    [Fact]
    public async Task The_same_email_can_be_invited_again()
    {
        string email = NewEmail();
        using HttpResponseMessage first = await InviteAsync(_owner, email);
        Guid revoked = (await first.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        (await RevokeAsync(_owner, _tenant, revoked)).EnsureSuccessStatusCode();

        using HttpResponseMessage again = await InviteAsync(_owner, email);

        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
        Guid renewed = (await again.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        Assert.NotEqual(revoked, renewed);
        Assert.Equal(1, await CountAsync($"tenant_invitations where tenant_id = '{_tenant}' and email = '{email}' and revoked_at is null and accepted_at is null"));
    }

    // Criterion 6.
    [Fact]
    public async Task Revoking_is_audited()
    {
        Guid admin = await CreateMemberAsync(_tenant, "ADMIN");
        Guid invitation = await InsertInvitationAsync(_tenant, NewEmail(), "STAFF");

        (await RevokeAsync(admin, _tenant, invitation)).EnsureSuccessStatusCode();

        Assert.Equal(1, await CountAsync(
            $"audit_logs where tenant_id = '{_tenant}' and entity = 'tenant_invitations' and entity_id = '{invitation}' and action = 'UPDATE' and user_id = '{admin}' and changes->'before'->>'revoked_at' is null and changes->'after'->>'revoked_at' is not null"));
    }

    // Criterion 8: the OWNER invitation is revoked only by the platform.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    public async Task The_owner_invitation_cannot_be_revoked(string role)
    {
        Guid user = role == "OWNER" ? _owner : await CreateMemberAsync(_tenant, role);
        Guid invitation = await InsertInvitationAsync(_tenant, NewEmail(), "OWNER");

        using HttpResponseMessage response = await RevokeAsync(user, _tenant, invitation);

        await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        Assert.Equal(0, await SqlAsync(_owner, $"with u as (update public.tenant_invitations set revoked_at = now() where id = '{invitation}' returning 1) select count(*) from u"));
        Assert.Equal(1, await CountAsync($"tenant_invitations where id = '{invitation}' and revoked_at is null"));
    }

    // Contract: 401.
    [Fact]
    public async Task A_session_is_required()
    {
        Guid invitation = await InsertInvitationAsync(_tenant, NewEmail(), "STAFF");
        using HttpClient client = _factory.CreateClient();

        using HttpResponseMessage response = await client.PostAsync(new Uri($"{Url(_tenant)}/{invitation}/revoke", UriKind.Relative), null);

        await AssertProblemAsync(response, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
    }

    private static string Url(Guid tenant) => $"/api/v1/tenants/{tenant}/invitations";

    private static string NewEmail() => $"{Guid.NewGuid():N}@invite.test";

    private static string Hash(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private HttpClient Client(Guid user)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return client;
    }

    private Task<HttpResponseMessage> RevokeAsync(Guid user, Guid tenant, Guid invitation) =>
        Client(user).PostAsync(new Uri($"{Url(tenant)}/{invitation}/revoke", UriKind.Relative), null);

    private Task<HttpResponseMessage> InviteAsync(Guid user, string email) => Client(user).PostAsJsonAsync(Url(_tenant), new { email, role = "STAFF" });

    private Task<long> SqlAsync(Guid user, string sql) =>
        _db.ScalarAsync<long>($"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{_tenant}'; {sql}", _db.AppApiConnectionString);

    private async Task<long> CountAsync(string from) => await _db.ScalarAsync<long>($"select count(*) from public.{from}");

    private async Task<string> RowAsync(Guid invitation) =>
        (await _db.ScalarAsync<string>($"select to_jsonb(i)::text from public.tenant_invitations i where id = '{invitation}'"))!;

    private async Task<Guid> CreateTenantAsync()
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenants (id, name, slug, business_type, status) values ('{id}', 'Club', 't-{id:N}', 'ACADEMY', 'ACTIVE')");
        return id;
    }

    private async Task<Guid> CreateMemberAsync(Guid tenant, string role)
    {
        var user = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into auth.users (id, email) values ('{user}', '{user:N}@member.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }

    private async Task<Guid> InsertInvitationAsync(Guid tenant, string email, string role, string? tokenHash = null)
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenant_invitations (id, tenant_id, email, role, token_hash, expires_at) values ('{id}', '{tenant}', '{email}', '{role}', '{tokenHash ?? id.ToString()}', now() + interval '3 days')");
        return id;
    }
}
