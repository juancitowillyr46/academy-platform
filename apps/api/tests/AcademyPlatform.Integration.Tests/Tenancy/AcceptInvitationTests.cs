using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.Tenancy;

/// <summary>HU-01.04: accepting an invitation, through the API and directly in the database.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class AcceptInvitationTests : IAsyncLifetime, IDisposable
{
    private const string Signature = "public.accept_invitation(text, uuid, text)";

    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private readonly string _token = NewToken();
    private Guid _tenant;
    private Guid _user;
    private Guid _invitation;

    public AcceptInvitationTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _user = await CreateUserAsync();
        _invitation = await InsertInvitationAsync(_tenant, EmailOf(_user), _token);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // Criterion 1. Accounts may keep capital letters in the email: the match ignores them.
    [Theory]
    [InlineData("STAFF")]
    [InlineData("OWNER")]
    public async Task Invited_user_accepts(string role)
    {
        await _db.ExecuteAsync($"update public.tenant_invitations set role = '{role}' where id = '{_invitation}'; update auth.users set email = upper(email) where id = '{_user}'");

        using HttpResponseMessage response = await AcceptAsync(_user, _token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(["name", "role", "tenantId"], body.EnumerateObject().Select(p => p.Name).Order());
        Assert.Equal(_tenant, body.GetProperty("tenantId").GetGuid());
        Assert.Equal("Club", body.GetProperty("name").GetString());
        Assert.Equal(role, body.GetProperty("role").GetString());
        Assert.Equal(1, await CountAsync($"tenant_members where tenant_id = '{_tenant}' and user_id = '{_user}' and role = '{role}' and status = 'ACTIVE' and created_by = '{_user}'"));
        Assert.Equal(1, await CountAsync($"tenant_invitations where id = '{_invitation}' and accepted_at is not null and updated_by = '{_user}'"));
        JsonElement mine = await Client(_user).GetFromJsonAsync<JsonElement>("/api/v1/me/tenants");
        Assert.Equal(_tenant, Assert.Single(mine.EnumerateArray()).GetProperty("tenantId").GetGuid());
    }

    // Criterion 2.
    [Theory]
    [InlineData("expires_at = now() - interval '1 second'")]
    [InlineData("revoked_at = now()")]
    [InlineData("accepted_at = now()")]
    [InlineData("token_hash = 'renewed-' || id::text")] // the old token is now unknown
    public async Task Unusable_tokens_are_rejected(string change)
    {
        await _db.ExecuteAsync($"update public.tenant_invitations set {change} where id = '{_invitation}'");
        await AssertRejectedAsync(_user, HttpStatusCode.Gone, "INVITATION_EXPIRED");
    }

    // Criterion 3.
    [Fact]
    public async Task Another_email_is_rejected() =>
        await AssertRejectedAsync(await CreateUserAsync(), HttpStatusCode.Forbidden, "INVITATION_EMAIL_MISMATCH");

    // Criterion 4.
    [Fact]
    public async Task Other_memberships_are_kept()
    {
        Guid tenantB = await CreateTenantAsync();
        await InsertMemberAsync(tenantB, _user, "ADMIN");
        string before = await RowsAsync("tenant_members", $"tenant_id = '{tenantB}'");

        using HttpResponseMessage response = await AcceptAsync(_user, _token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, await CountAsync($"tenant_members where user_id = '{_user}'"));
        Assert.Equal(before, await RowsAsync("tenant_members", $"tenant_id = '{tenantB}'"));
    }

    // Criterion 5.
    [Fact]
    public async Task Unconfirmed_email_is_rejected()
    {
        await _db.ExecuteAsync($"update auth.users set email_confirmed_at = null where id = '{_user}'");
        await AssertRejectedAsync(_user, HttpStatusCode.Forbidden, "EMAIL_NOT_CONFIRMED");
    }

    // Criterion 6.
    [Theory]
    [InlineData("ACTIVE", "ALREADY_MEMBER")]
    [InlineData("DISABLED", "MEMBER_DISABLED")]
    public async Task Existing_membership_is_not_changed(string status, string code)
    {
        await InsertMemberAsync(_tenant, _user, "VIEWER", status);
        await AssertRejectedAsync(_user, HttpStatusCode.Conflict, code);
    }

    // Criterion 7.
    [Fact]
    public async Task Suspended_academy_is_rejected_and_hidden_from_other_emails()
    {
        await _db.ExecuteAsync($"update public.tenants set status = 'SUSPENDED' where id = '{_tenant}'");
        await AssertRejectedAsync(_user, HttpStatusCode.Forbidden, "TENANT_SUSPENDED");
        await AssertRejectedAsync(await CreateUserAsync(), HttpStatusCode.Forbidden, "INVITATION_EMAIL_MISMATCH");
    }

    // Criterion 8: an open transaction holds the invitation until both requests are waiting for it.
    [Fact]
    public async Task Simultaneous_accepts_create_one_membership()
    {
        await using var connection = new NpgsqlConnection(_db.AdminConnectionString);
        await connection.OpenAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();
        await using (var lockRow = new NpgsqlCommand($"select 1 from public.tenant_invitations where id = '{_invitation}' for update", connection, transaction))
        {
            await lockRow.ExecuteNonQueryAsync();
        }

        Task<HttpResponseMessage>[] requests = [AcceptAsync(_user, _token), AcceptAsync(_user, _token)];
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (await _db.ScalarAsync<long>("select count(*) from pg_stat_activity where wait_event_type = 'Lock' and query like '%accept_invitation%' and pid <> pg_backend_pid()") < 2)
        {
            await Task.Delay(50, timeout.Token);
        }

        await transaction.CommitAsync();
        HttpResponseMessage[] responses = await Task.WhenAll(requests);

        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.Gone], responses.Select(r => r.StatusCode).Order());
        Assert.Equal(1, await CountAsync($"tenant_members where tenant_id = '{_tenant}'"));
        Assert.All(responses, r => r.Dispose());
    }

    // Criterion 9.
    [Fact]
    public async Task Accepting_is_audited_without_the_token()
    {
        using HttpResponseMessage response = await AcceptAsync(_user, _token);

        Assert.Equal(2, await CountAsync($"audit_logs where tenant_id = '{_tenant}' and user_id = '{_user}' and actor_type = 'USER' and request_id is not null"));
        Assert.Equal(1, await CountAsync($"audit_logs a join public.tenant_members m on m.id = a.entity_id where a.tenant_id = '{_tenant}' and a.entity = 'tenant_members' and a.action = 'CREATE' and a.changes->'before' = 'null' and a.changes->'after'->>'role' = 'STAFF' and not a.changes->'after' ? 'created_by'"));
        using var json = JsonDocument.Parse((await _db.ScalarAsync<string>($"select changes::text from public.audit_logs where entity = 'tenant_invitations' and action = 'UPDATE' and entity_id = '{_invitation}'"))!);
        Assert.Equal("""{"accepted_at": null}""", json.RootElement.GetProperty("before").GetRawText());
        Assert.Equal("accepted_at", Assert.Single(json.RootElement.GetProperty("after").EnumerateObject()).Name);
        string all = (await _db.ScalarAsync<string>($"select string_agg(changes::text, ' ') from public.audit_logs where tenant_id = '{_tenant}'"))!;
        Assert.DoesNotContain(_token, all, StringComparison.Ordinal);
        Assert.DoesNotContain(Hash(_token), all, StringComparison.Ordinal);
    }

    // Criterion 10.
    [Fact]
    public async Task Accepting_touches_nothing_else()
    {
        Guid tenantB = await CreateTenantAsync();
        await InsertInvitationAsync(tenantB, EmailOf(_user), NewToken());
        await InsertInvitationAsync(_tenant, "other@invited.test", NewToken());
        await InsertMemberAsync(tenantB, await CreateUserAsync(), "OWNER");
        string others = $"id <> '{_invitation}' and tenant_id in ('{_tenant}', '{tenantB}')";
        string invitations = await RowsAsync("tenant_invitations", others);
        string members = await RowsAsync("tenant_members", $"tenant_id = '{tenantB}'");

        using HttpResponseMessage response = await AcceptAsync(_user, _token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(invitations, await RowsAsync("tenant_invitations", others));
        Assert.Equal(members, await RowsAsync("tenant_members", $"tenant_id = '{tenantB}'"));
        Assert.Equal(0, await CountAsync($"audit_logs where tenant_id = '{tenantB}'"));
    }

    // Criterion 10.
    [Fact]
    public async Task A_session_is_required()
    {
        using HttpResponseMessage response = await _factory.CreateClient().PostAsync(Url(_token), null);

        await AssertProblemAsync(response, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
        Assert.Equal("EMAIL_NOT_CONFIRMED", await _db.ScalarAsync<string>($"select result from public.accept_invitation('{Hash(_token)}', '{Guid.NewGuid()}', null)", _db.AppApiConnectionString));
        Assert.Equal(0, await CountAsync($"tenant_members where tenant_id = '{_tenant}'"));
        Assert.Equal(0, await CountAsync($"tenant_invitations where id = '{_invitation}' and accepted_at is not null"));
    }

    // Criterion 10.
    [Theory]
    [InlineData("app_api", true)]
    [InlineData("anon", false)]
    [InlineData("authenticated", false)]
    [InlineData("service_role", false)]
    public async Task Only_app_api_can_execute_the_function(string role, bool allowed) =>
        Assert.Equal(allowed, await _db.ScalarAsync<bool>($"select has_function_privilege('{role}', '{Signature}', 'execute')"));

    private static string NewToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    private static string Hash(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static string Url(string token) => $"/api/v1/invitations/{token}/accept";

    private static string EmailOf(Guid user) => $"{user:N}@invited.test";

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private async Task AssertRejectedAsync(Guid user, HttpStatusCode status, string code)
    {
        string before = await StateAsync();
        using HttpResponseMessage response = await AcceptAsync(user, _token);
        await AssertProblemAsync(response, status, code);
        Assert.Equal(before, await StateAsync());
    }

    private async Task<string> StateAsync() =>
        await RowsAsync("tenant_invitations", $"tenant_id = '{_tenant}'") + await RowsAsync("tenant_members", $"tenant_id = '{_tenant}'") + await RowsAsync("audit_logs", $"tenant_id = '{_tenant}'");

    private async Task<string> RowsAsync(string table, string where) =>
        (await _db.ScalarAsync<string>($"select coalesce(jsonb_agg(to_jsonb(x) order by x.id), '[]')::text from public.{table} x where {where}"))!;

    private HttpClient Client(Guid user)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return client;
    }

    private Task<HttpResponseMessage> AcceptAsync(Guid user, string token) => Client(user).PostAsync(Url(token), null);

    private async Task<long> CountAsync(string from) => await _db.ScalarAsync<long>($"select count(*) from public.{from}");

    private async Task<Guid> CreateTenantAsync()
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenants (id, name, slug, business_type, status) values ('{id}', 'Club', 't-{id:N}', 'ACADEMY', 'ACTIVE')");
        return id;
    }

    private async Task<Guid> CreateUserAsync()
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into auth.users (id, email, email_confirmed_at) values ('{id}', '{EmailOf(id)}', now())");
        return id;
    }

    private Task InsertMemberAsync(Guid tenant, Guid user, string role, string status = "ACTIVE") =>
        _db.ExecuteAsync($"insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', '{status}')");

    private async Task<Guid> InsertInvitationAsync(Guid tenant, string email, string token)
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenant_invitations (id, tenant_id, email, role, token_hash, expires_at) values ('{id}', '{tenant}', '{email}', 'STAFF', '{Hash(token)}', now() + interval '3 days')");
        return id;
    }
}
