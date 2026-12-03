using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.Tenancy;

/// <summary>HU-01.05: listing, disabling and reactivating members, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class MemberTests : IAsyncLifetime, IDisposable
{
    private const string Signature = "public.tenant_member_identities(uuid[])";

    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Member _owner = null!;
    private Member _staff = null!;

    public MemberTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _owner = await CreateMemberAsync(_tenant, "OWNER");
        _staff = await CreateMemberAsync(_tenant, "STAFF");
    }

    // The seed test counts every profile.
    public Task DisposeAsync() => _db.ExecuteAsync($"delete from public.profiles where id = '{_staff.User}'");

    public void Dispose() => _factory.Dispose();

    // Criterion 1.
    [Fact]
    public async Task Owner_disables_a_member()
    {
        string account = await AccountAsync(_staff);

        using HttpResponseMessage response = await ChangeAsync(_owner, _tenant, _staff.Id, "DISABLED");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(["id", "status"], body.EnumerateObject().Select(p => p.Name).Order());
        Assert.Equal(_staff.Id, body.GetProperty("id").GetGuid());
        Assert.Equal("DISABLED", body.GetProperty("status").GetString());
        using HttpResponseMessage entry = await ListAsync(_staff, _tenant);
        await AssertProblemAsync(entry, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        Assert.Equal(account, await AccountAsync(_staff));
    }

    // Criterion 2.
    [Fact]
    public async Task The_last_owner_cannot_be_disabled()
    {
        Member disabledOwner = await CreateMemberAsync(_tenant, "OWNER", "DISABLED"); // does not count

        using HttpResponseMessage response = await ChangeAsync(_owner, _tenant, _owner.Id, "DISABLED");
        PostgresException byStatus = await Assert.ThrowsAsync<PostgresException>(() => UpdateAsync(_owner, $"status = 'DISABLED' where id = '{_owner.Id}'"));
        PostgresException byRole = await Assert.ThrowsAsync<PostgresException>(() => UpdateAsync(_owner, $"role = 'STAFF' where id = '{_owner.Id}'"));

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "LAST_OWNER");
        Assert.Equal("AP001", byStatus.SqlState);
        Assert.Equal("AP001", byRole.SqlState);
        Assert.Equal("ACTIVE", await StatusAsync(_owner));
        Assert.Equal("DISABLED", await StatusAsync(disabledOwner));
        Assert.Equal(0, await CountAsync($"audit_logs where tenant_id = '{_tenant}'"));
    }

    // Criterion 2: the change of an owner who loses access is audited too.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task With_another_owner_an_owner_can_be_disabled(bool self)
    {
        Member other = await CreateMemberAsync(_tenant, "OWNER");
        Member target = self ? _owner : other;

        using HttpResponseMessage response = await ChangeAsync(_owner, _tenant, target.Id, "DISABLED");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("DISABLED", await StatusAsync(target));
        Assert.Equal(1, await CountAsync($"audit_logs where entity_id = '{target.Id}' and user_id = '{_owner.User}'"));
    }

    // Criterion 3.
    [Fact]
    public async Task Changes_are_audited_once()
    {
        using HttpResponseMessage first = await ChangeAsync(_owner, _tenant, _staff.Id, "DISABLED");
        using HttpResponseMessage repeated = await ChangeAsync(_owner, _tenant, _staff.Id, "DISABLED");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, repeated.StatusCode);
        Assert.Equal(1, await CountAsync($"audit_logs where tenant_id = '{_tenant}'"));
        Assert.Equal(1, await CountAsync($"audit_logs where entity = 'tenant_members' and entity_id = '{_staff.Id}' and action = 'UPDATE' and user_id = '{_owner.User}' and changes->'before'->>'status' = 'ACTIVE' and changes->'after'->>'status' = 'DISABLED'"));
    }

    // Criteria 4 and 11.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    public async Task Owner_and_admin_list_the_members(string role)
    {
        Member reader = await CreateMemberAsync(_tenant, role);
        Member disabled = await CreateMemberAsync(_tenant, "VIEWER", "DISABLED");
        await _db.ExecuteAsync($"insert into public.profiles (id, full_name) values ('{_staff.User}', 'Sara Staff')");

        using HttpResponseMessage all = await ListAsync(reader, _tenant);
        using HttpResponseMessage second = await ListAsync(reader, _tenant, "?page=2&pageSize=3");

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        JsonElement body = await all.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(4, body.GetProperty("totalCount").GetInt32());
        JsonElement[] items = [.. body.GetProperty("items").EnumerateArray()];
        Assert.Equal([_owner.Id, _staff.Id, reader.Id, disabled.Id], items.Select(i => i.GetProperty("id").GetGuid()));
        Assert.Equal(["email", "fullName", "id", "joinedAt", "role", "status"], items[1].EnumerateObject().Select(p => p.Name).Order());
        Assert.Equal("Sara Staff", items[1].GetProperty("fullName").GetString());
        Assert.Equal(EmailOf(_staff.User), items[1].GetProperty("email").GetString());
        Assert.Equal(JsonValueKind.Null, items[3].GetProperty("fullName").ValueKind); // no profile
        Assert.Equal(EmailOf(disabled.User), items[3].GetProperty("email").GetString());
        Assert.Equal("VIEWER", items[3].GetProperty("role").GetString());
        Assert.Equal("DISABLED", items[3].GetProperty("status").GetString());
        JsonElement page = await second.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(disabled.Id, Assert.Single(page.GetProperty("items").EnumerateArray()).GetProperty("id").GetGuid());
        Assert.Equal(2, page.GetProperty("totalPages").GetInt32());
    }

    // Criterion 4.
    [Theory]
    [InlineData("STAFF")]
    [InlineData("VIEWER")]
    public async Task Other_roles_cannot_list(string role)
    {
        Member reader = await CreateMemberAsync(_tenant, role);

        using HttpResponseMessage response = await ListAsync(reader, _tenant);

        await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        Assert.Equal(0, await IdentitiesAsync(reader, _tenant, _staff));
    }

    // Criterion 5.
    [Theory]
    [InlineData("ADMIN")]
    [InlineData("STAFF")]
    [InlineData("VIEWER")]
    public async Task Other_roles_cannot_change_the_status(string role)
    {
        Member member = await CreateMemberAsync(_tenant, role);

        using HttpResponseMessage response = await ChangeAsync(member, _tenant, _staff.Id, "DISABLED");

        await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        Assert.Equal(0, await UpdateAsync(member, $"status = 'DISABLED' where id = '{_staff.Id}'"));
        Assert.Equal("ACTIVE", await StatusAsync(_staff));
    }

    // Criterion 6.
    [Fact]
    public async Task Owner_reactivates_a_member()
    {
        using HttpResponseMessage off = await ChangeAsync(_owner, _tenant, _staff.Id, "DISABLED");
        using HttpResponseMessage on = await ChangeAsync(_owner, _tenant, _staff.Id, "ACTIVE");

        Assert.Equal(HttpStatusCode.OK, off.StatusCode);
        Assert.Equal(HttpStatusCode.OK, on.StatusCode);
        using HttpResponseMessage entry = await ListAsync(_staff, _tenant);
        await AssertProblemAsync(entry, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE"); // inside again, as STAFF
    }

    // Criterion 7.
    [Fact]
    public async Task Members_are_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        Member ownerB = await CreateMemberAsync(tenantB, "OWNER");
        Member staffB = await CreateMemberAsync(tenantB, "STAFF");

        using HttpResponseMessage list = await ListAsync(_owner, tenantB);
        using HttpResponseMessage throughB = await ChangeAsync(_owner, tenantB, staffB.Id, "DISABLED");
        using HttpResponseMessage throughA = await ChangeAsync(_owner, _tenant, staffB.Id, "DISABLED");
        using HttpResponseMessage missing = await ChangeAsync(_owner, _tenant, Guid.NewGuid(), "DISABLED");

        foreach (HttpResponseMessage response in new[] { list, throughB, throughA, missing })
        {
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        Assert.Equal("ACTIVE", await StatusAsync(staffB));
        Assert.Equal(1, await IdentitiesAsync(_owner, _tenant, _staff, ownerB, staffB)); // only its own member
        Assert.Equal(0, await IdentitiesAsync(_owner, tenantB, ownerB, staffB));
    }

    // Criterion 7.
    [Fact]
    public async Task A_session_is_required()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage list = await client.GetAsync(Url(_tenant));
        using HttpResponseMessage change = await client.PatchAsJsonAsync($"{Url(_tenant)}/{_staff.Id}", new { status = "DISABLED" });

        await AssertProblemAsync(list, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
        await AssertProblemAsync(change, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
    }

    // Criterion 7.
    [Theory]
    [InlineData("app_api", true)]
    [InlineData("anon", false)]
    [InlineData("authenticated", false)]
    [InlineData("service_role", false)]
    public async Task Only_app_api_can_execute_the_function(string role, bool allowed) =>
        Assert.Equal(allowed, await _db.ScalarAsync<bool>($"select has_function_privilege('{role}', '{Signature}', 'execute')"));

    // Criterion 8: an open transaction holds the academy row until both requests are waiting for it.
    [Fact]
    public async Task Two_owners_cannot_disable_each_other_at_once()
    {
        Member other = await CreateMemberAsync(_tenant, "OWNER");
        await using var connection = new NpgsqlConnection(_db.AdminConnectionString);
        await connection.OpenAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();
        await using (var lockRow = new NpgsqlCommand($"select 1 from public.tenants where id = '{_tenant}' for no key update", connection, transaction))
        {
            await lockRow.ExecuteNonQueryAsync();
        }

        Task<HttpResponseMessage>[] requests = [ChangeAsync(_owner, _tenant, other.Id, "DISABLED"), ChangeAsync(other, _tenant, _owner.Id, "DISABLED")];
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (await _db.ScalarAsync<long>("select count(*) from pg_stat_activity where wait_event_type = 'Lock' and query like '%tenant_members%' and pid <> pg_backend_pid()") < 2)
        {
            await Task.Delay(50, timeout.Token);
        }

        await transaction.CommitAsync();
        HttpResponseMessage[] responses = await Task.WhenAll(requests);

        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.Conflict], responses.Select(r => r.StatusCode).Order());
        await AssertProblemAsync(responses.Single(r => r.StatusCode == HttpStatusCode.Conflict), HttpStatusCode.Conflict, "LAST_OWNER");
        Assert.Equal(1, await CountAsync($"tenant_members where tenant_id = '{_tenant}' and role = 'OWNER' and status = 'ACTIVE'"));
        Assert.All(responses, r => r.Dispose());
    }

    // Criterion 9.
    [Fact]
    public async Task A_membership_keeps_its_user_and_academy()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid newUser = await CreateUserAsync();

        PostgresException user = await Assert.ThrowsAsync<PostgresException>(() => UpdateAsync(_owner, $"user_id = '{newUser}' where id = '{_staff.Id}'"));
        PostgresException tenant = await Assert.ThrowsAsync<PostgresException>(() => UpdateAsync(_owner, $"tenant_id = '{tenantB}' where id = '{_staff.Id}'"));

        Assert.Equal("AP002", user.SqlState);
        Assert.Equal("AP002", tenant.SqlState);
    }

    // Criterion 10.
    [Theory]
    [InlineData("""{ "status": "DELETED" }""")]
    [InlineData("""{ "status": null }""")]
    [InlineData("{ }")]
    public async Task Invalid_status_is_rejected(string json)
    {
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        using HttpResponseMessage response = await Client(_owner).PatchAsync($"{Url(_tenant)}/{_staff.Id}", content);

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
        Assert.Equal("ACTIVE", await StatusAsync(_staff));
    }

    private static string Url(Guid tenant) => $"/api/v1/tenants/{tenant}/members";

    private static string EmailOf(Guid user) => $"{user:N}@member.test";

    private static string Session(Member member, Guid tenant) =>
        $"set request.jwt.claims = '{{\"sub\":\"{member.User}\"}}'; set request.jwt.claim.sub = '{member.User}'; set app.tenant_id = '{tenant}'; ";

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private HttpClient Client(Member member)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(member.User));
        return client;
    }

    private Task<HttpResponseMessage> ListAsync(Member member, Guid tenant, string query = "") => Client(member).GetAsync(Url(tenant) + query);

    private Task<HttpResponseMessage> ChangeAsync(Member member, Guid tenant, Guid target, string status) =>
        Client(member).PatchAsJsonAsync($"{Url(tenant)}/{target}", new { status });

    private async Task<long> UpdateAsync(Member member, string change) =>
        await _db.ScalarAsync<long>(Session(member, _tenant) + $"with u as (update public.tenant_members set {change} returning 1) select count(*) from u", _db.AppApiConnectionString);

    private async Task<long> IdentitiesAsync(Member member, Guid tenant, params Member[] targets) =>
        await _db.ScalarAsync<long>(Session(member, tenant) + $"select count(*) from public.tenant_member_identities(array[{string.Join(',', targets.Select(t => $"'{t.User}'"))}]::uuid[])", _db.AppApiConnectionString);

    private async Task<long> CountAsync(string from) => await _db.ScalarAsync<long>($"select count(*) from public.{from}");

    private async Task<string> StatusAsync(Member member) => (await _db.ScalarAsync<string>($"select status from public.tenant_members where id = '{member.Id}'"))!;

    private async Task<string> AccountAsync(Member member) => (await _db.ScalarAsync<string>($"select to_jsonb(u)::text from auth.users u where id = '{member.User}'"))!;

    private async Task<Guid> CreateTenantAsync()
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenants (id, name, slug, business_type, status) values ('{id}', 'Club', 't-{id:N}', 'ACADEMY', 'ACTIVE')");
        return id;
    }

    private async Task<Guid> CreateUserAsync()
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into auth.users (id, email) values ('{id}', '{EmailOf(id)}')");
        return id;
    }

    private async Task<Member> CreateMemberAsync(Guid tenant, string role, string status = "ACTIVE")
    {
        var member = new Member(Guid.CreateVersion7(), await CreateUserAsync());
        await _db.ExecuteAsync($"insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{member.Id}', '{tenant}', '{member.User}', '{role}', '{status}')");
        return member;
    }

    private sealed record Member(Guid Id, Guid User);
}
