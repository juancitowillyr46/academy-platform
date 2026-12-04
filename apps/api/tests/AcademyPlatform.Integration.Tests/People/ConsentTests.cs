using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-02.02: registering, listing and revoking data consents, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class ConsentTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _owner;
    private Guid _staff;
    private Guid _child;
    private Guid _guardian;

    public ConsentTests(DatabaseFixture db)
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
        _guardian = await CreatePersonAsync(_tenant, null);
        _child = await CreatePlayerAsync(_tenant, "2016-05-14", _guardian, "MOTHER");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // Criterion 1.
    [Theory]
    [InlineData("OWNER", "GENERAL", "APP")]
    [InlineData("ADMIN", "IMAGES", "PAPER")]
    [InlineData("STAFF", "GENERAL", "WHATSAPP")]
    public async Task Registers_the_consent_of_a_linked_guardian(string role, string purpose, string channel)
    {
        Guid user = await CreateMemberAsync(_tenant, role);

        using HttpResponseMessage response = await RegisterAsync(user, _tenant, Body(b =>
        {
            b["purpose"] = purpose;
            b["channel"] = channel;
        }));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal($"{Url(_tenant)}?subjectPersonId={_child}", response.Headers.Location!.ToString());
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(
            ["channel", "grantedAt", "grantedByPersonId", "id", "policyVersion", "purpose", "revokedAt", "subjectPersonId"],
            body.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(1, await CountAsync($"""
            data_consents where id = '{body.GetProperty("id").GetGuid()}' and tenant_id = '{_tenant}' and subject_person_id = '{_child}' and granted_by_person_id = '{_guardian}'
            and purpose = '{purpose}' and policy_version = '1.0' and channel = '{channel}' and granted_at > now() - interval '1 minute' and granted_at <= now() + interval '1 minute' and revoked_at is null
            """));
    }

    // Criterion 2.
    [Fact]
    public async Task An_unlinked_guardian_cannot_authorize()
    {
        Guid other = await CreatePersonAsync(_tenant, null);
        await CreatePlayerAsync(_tenant, "2015-01-01", other, "FATHER");

        using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body(b => b["grantedByPersonId"] = other.ToString()));

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "GUARDIAN_NOT_LINKED");
        Assert.Equal(0, await ConsentsAsync());
    }

    // Criterion 3.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    public async Task Revokes_once_without_deleting(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        Guid id = await RegisteredAsync();

        using HttpResponseMessage first = await RevokeAsync(user, _tenant, id);
        string row = await RowAsync(id);
        using HttpResponseMessage repeated = await RevokeAsync(user, _tenant, id);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        JsonElement body = await first.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(["id", "revokedAt"], body.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(HttpStatusCode.OK, repeated.StatusCode);
        Assert.Equal(row, await RowAsync(id));
        Assert.Equal(1, await CountAsync($"data_consents where id = '{id}' and revoked_at is not null"));
        Assert.Equal(1, await CountAsync($"audit_logs where entity_id = '{id}' and action = 'UPDATE'"));
    }

    // Criterion 3.
    [Fact]
    public async Task Two_revocations_at_once()
    {
        Guid id = await RegisteredAsync();

        HttpResponseMessage[] responses = await AtOnceAsync(
            $"select 1 from public.data_consents where id = '{id}' for update", () => RevokeAsync(_owner, _tenant, id), () => RevokeAsync(_owner, _tenant, id));

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.Equal(1, await CountAsync($"audit_logs where entity_id = '{id}' and action = 'UPDATE'"));
    }

    // Criterion 4.
    [Fact]
    public async Task Permissions()
    {
        Guid viewer = await CreateMemberAsync(_tenant, "VIEWER");
        Guid id = await RegisteredAsync();

        using HttpResponseMessage register = await RegisterAsync(viewer, _tenant, Body(b => b["policyVersion"] = "2.0"));
        using HttpResponseMessage list = await ListAsync(viewer, _tenant, _child);
        using HttpResponseMessage viewerRevoke = await RevokeAsync(viewer, _tenant, id);
        using HttpResponseMessage staffRevoke = await RevokeAsync(_staff, _tenant, id);

        foreach (HttpResponseMessage response in (HttpResponseMessage[])[register, list, viewerRevoke, staffRevoke])
        {
            await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        }

        Assert.Equal("42501", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(viewer, _tenant, Insert(_tenant)))).SqlState);
        Assert.Equal(0, await SqlAsync(viewer, _tenant, "select count(*) from public.data_consents"));
        Assert.Equal(1, await SqlAsync(_staff, _tenant, "select count(*) from public.data_consents"));
        Assert.Equal(0, await SqlAsync(viewer, _tenant, Update(id, "revoked_at = now()")));
        Assert.Equal(0, await SqlAsync(_staff, _tenant, Update(id, "revoked_at = now()")));
        Assert.Equal(1, await SqlAsync(_owner, _tenant, Update(id, "revoked_at = now()")));
    }

    // Criterion 5: A cannot read or write B.
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid ownerB = await CreateMemberAsync(tenantB, "OWNER");
        Guid guardianB = await CreatePersonAsync(tenantB, null);
        Guid childB = await CreatePlayerAsync(tenantB, "2016-01-01", guardianB, "MOTHER");
        using HttpResponseMessage registered = await RegisterAsync(ownerB, tenantB, Body(b => Set(b, childB, guardianB)));
        Guid consentB = (await registered.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        string row = await RowAsync(consentB);

        Task<HttpResponseMessage>[] requests =
        [
            RegisterAsync(_owner, tenantB, Body(b => Set(b, childB, guardianB))),
            RegisterAsync(_owner, _tenant, Body(b => Set(b, childB, guardianB))),
            RegisterAsync(_owner, _tenant, Body(b => b["grantedByPersonId"] = guardianB.ToString())),
            ListAsync(_owner, tenantB, childB),
            ListAsync(_owner, _tenant, childB),
            RevokeAsync(_owner, tenantB, consentB),
            RevokeAsync(_owner, _tenant, consentB),
        ];
        foreach (HttpResponseMessage response in await Task.WhenAll(requests))
        {
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
            response.Dispose();
        }

        foreach (Guid session in (Guid[])[_tenant, tenantB])
        {
            Assert.Equal(0, await SqlAsync(_owner, session, $"select count(*) from public.data_consents where tenant_id = '{tenantB}'"));
            Assert.Equal(0, await SqlAsync(_owner, session, Update(consentB, "revoked_at = now()")));
            Assert.Equal("42501", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_owner, session, Insert(tenantB, childB, guardianB)))).SqlState);
        }

        // A consent of A cannot point to people of B.
        Assert.Equal("23503", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_owner, _tenant, Insert(_tenant, _child, guardianB)))).SqlState);
        Assert.Equal(row, await RowAsync(consentB));
        Assert.Equal(0, await ConsentsAsync());
    }

    // Contract: 401.
    [Fact]
    public async Task A_session_is_required()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage register = await client.PostAsJsonAsync(Url(_tenant), Body());
        using HttpResponseMessage list = await client.GetAsync($"{Url(_tenant)}?subjectPersonId={_child}");
        using HttpResponseMessage revoke = await client.PostAsync($"{Url(_tenant)}/{Guid.CreateVersion7()}/revoke", null);

        foreach (HttpResponseMessage response in (HttpResponseMessage[])[register, list, revoke])
        {
            await AssertProblemAsync(response, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
        }
    }

    // Criterion 6.
    [Fact]
    public async Task Unknown_people_and_consents_are_not_found()
    {
        var unknown = Guid.CreateVersion7();
        Task<HttpResponseMessage>[] requests =
        [
            RegisterAsync(_owner, _tenant, Body(b => b["subjectPersonId"] = unknown.ToString())),
            RegisterAsync(_owner, _tenant, Body(b => b["grantedByPersonId"] = unknown.ToString())),
            ListAsync(_owner, _tenant, unknown),
            RevokeAsync(_owner, _tenant, unknown),
        ];
        foreach (HttpResponseMessage response in await Task.WhenAll(requests))
        {
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
            response.Dispose();
        }
    }

    // Criterion 7.
    [Fact]
    public async Task Adults_authorize_for_themselves_and_minors_never_do()
    {
        Guid adult = await CreatePlayerAsync(_tenant, "1990-01-01", _guardian, "OTHER");
        Guid minorGuardian = await CreatePersonAsync(_tenant, "2012-01-01");
        Guid sibling = await CreatePlayerAsync(_tenant, "2016-01-01", minorGuardian, "OTHER");

        foreach (Guid self in (Guid[])[adult, _guardian])
        {
            using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body(b => Set(b, self, self)));
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        (Guid Subject, Guid Grantor)[] rejected = [(adult, _guardian), (_guardian, adult), (_child, _child), (sibling, minorGuardian)];
        foreach ((Guid subject, Guid grantor) in rejected)
        {
            using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body(b => Set(b, subject, grantor)));
            await AssertProblemAsync(response, HttpStatusCode.Conflict, "GUARDIAN_NOT_LINKED");
        }

        Assert.Equal(2, await ConsentsAsync());
    }

    // Criterion 8.
    [Fact]
    public async Task An_active_consent_is_not_repeated()
    {
        await RegisteredAsync();

        using HttpResponseMessage repeated = await RegisterAsync(_staff, _tenant, Body(b => b["channel"] = "PAPER"));
        using HttpResponseMessage version = await RegisterAsync(_staff, _tenant, Body(b => b["policyVersion"] = "2.0"));
        using HttpResponseMessage purpose = await RegisterAsync(_staff, _tenant, Body(b => b["purpose"] = "IMAGES"));

        await AssertProblemAsync(repeated, HttpStatusCode.Conflict, "CONSENT_ALREADY_EXISTS");
        Assert.Equal(HttpStatusCode.Created, version.StatusCode);
        Assert.Equal(HttpStatusCode.Created, purpose.StatusCode);
        Assert.Equal(3, await ConsentsAsync());
    }

    // Criterion 8: an open transaction holds the academy row, which the foreign keys need, until both requests are waiting.
    [Fact]
    public async Task The_same_consent_at_once()
    {
        HttpResponseMessage[] responses = await AtOnceAsync(
            $"select 1 from public.tenants where id = '{_tenant}' for update", () => RegisterAsync(_staff, _tenant, Body()), () => RegisterAsync(_staff, _tenant, Body()));

        Assert.Equal([HttpStatusCode.Created, HttpStatusCode.Conflict], responses.Select(r => r.StatusCode).Order());
        await AssertProblemAsync(responses.Single(r => r.StatusCode == HttpStatusCode.Conflict), HttpStatusCode.Conflict, "CONSENT_ALREADY_EXISTS");
        Assert.Equal(1, await ConsentsAsync());
    }

    // Criteria 9 and 10.
    [Fact]
    public async Task Revoked_consents_can_be_granted_again_and_the_list_shows_both()
    {
        Guid revoked = await RegisteredAsync();
        (await RevokeAsync(_owner, _tenant, revoked)).EnsureSuccessStatusCode();
        Guid active = await RegisteredAsync();
        (await RegisterAsync(_staff, _tenant, Body(b => Set(b, _guardian, _guardian)))).EnsureSuccessStatusCode(); // another person

        using HttpResponseMessage all = await ListAsync(_staff, _tenant, _child);
        using HttpResponseMessage second = await ListAsync(_staff, _tenant, _child, "&page=2&pageSize=1");

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        JsonElement body = await all.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(2, body.GetProperty("totalCount").GetInt32());
        JsonElement[] items = [.. body.GetProperty("items").EnumerateArray()];
        Assert.Equal([active, revoked], items.Select(i => i.GetProperty("id").GetGuid()));
        Assert.Equal(JsonValueKind.Null, items[0].GetProperty("revokedAt").ValueKind);
        Assert.Equal(JsonValueKind.String, items[1].GetProperty("revokedAt").ValueKind);
        Assert.Equal("GENERAL", items[0].GetProperty("purpose").GetString());
        JsonElement page = await second.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal([revoked], page.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("id").GetGuid()));
        Assert.Equal(2, page.GetProperty("totalPages").GetInt32());
    }

    // Criterion 11.
    [Theory]
    [InlineData("subjectPersonId", null)]
    [InlineData("grantedByPersonId", null)]
    [InlineData("purpose", null)]
    [InlineData("purpose", "HEALTH")]
    [InlineData("policyVersion", null)]
    [InlineData("policyVersion", "1 0")]
    [InlineData("policyVersion", "123456789012345678901")]
    [InlineData("channel", null)]
    public async Task Invalid_data(string field, string? value)
    {
        using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body(b => b[field] = value));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
        Assert.Contains(field, body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
        Assert.Equal(0, await ConsentsAsync());
    }

    // Criterion 11.
    [Fact]
    public async Task The_list_needs_a_person()
    {
        using HttpResponseMessage response = await Client(_staff).GetAsync(Url(_tenant));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
    }

    // Criterion 12.
    [Fact]
    public async Task Saved_consents_are_immutable()
    {
        Guid id = await RegisteredAsync();
        string[] changes =
        [
            $"id = '{Guid.CreateVersion7()}'", $"subject_person_id = '{_guardian}'", $"granted_by_person_id = '{_child}'", "purpose = 'IMAGES'", "policy_version = '9'",
            "channel = 'PAPER'", "evidence_path = 'x'", "granted_at = now() - interval '1 day'", "created_at = now() - interval '1 day'",
        ];
        foreach (string change in changes)
        {
            Assert.Equal("AP004", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_owner, _tenant, Update(id, change)))).SqlState);
        }

        Assert.Equal(1, await SqlAsync(_owner, _tenant, Update(id, "revoked_at = now()")));
        foreach (string change in (string[])["revoked_at = null", "revoked_at = now() + interval '1 day'"])
        {
            Assert.Equal("AP004", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_owner, _tenant, Update(id, change)))).SqlState);
        }

        PostgresException delete = await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_owner, _tenant, $"with d as (delete from public.data_consents where id = '{id}' returning 1) select count(*) from d"));
        Assert.Equal("42501", delete.SqlState);
    }

    // Criterion 13.
    [Fact]
    public async Task Changes_are_audited()
    {
        Guid id = await RegisteredAsync();
        (await RevokeAsync(_owner, _tenant, id)).EnsureSuccessStatusCode();

        string logs = $"audit_logs where tenant_id = '{_tenant}' and entity = 'data_consents' and entity_id = '{id}'";
        Assert.Equal(2, await CountAsync(logs));
        Assert.Equal(1, await CountAsync($"{logs} and action = 'CREATE' and user_id = '{_staff}'"));
        Assert.Equal(1, await CountAsync($"{logs} and action = 'UPDATE' and user_id = '{_owner}' and changes->'after' ? 'revoked_at'"));
    }

    private static string Url(Guid tenant) => $"/api/v1/tenants/{tenant}/consents";

    private static void Set(JsonObject body, Guid subject, Guid grantor)
    {
        body["subjectPersonId"] = subject.ToString();
        body["grantedByPersonId"] = grantor.ToString();
    }

    private static string Update(Guid id, string change) =>
        $"with u as (update public.data_consents set {change} where id = '{id}' returning 1) select count(*) from u";

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private string Insert(Guid tenant, Guid? subject = null, Guid? grantor = null) =>
        $"with i as (insert into public.data_consents (id, tenant_id, subject_person_id, granted_by_person_id, purpose, policy_version, channel, granted_at) values ('{Guid.CreateVersion7()}', '{tenant}', '{subject ?? _child}', '{grantor ?? _guardian}', 'GENERAL', '9', 'APP', now()) returning 1) select count(*) from i";

    private JsonObject Body(Action<JsonObject>? change = null)
    {
        var body = new JsonObject
        {
            ["subjectPersonId"] = _child.ToString(),
            ["grantedByPersonId"] = _guardian.ToString(),
            ["purpose"] = "GENERAL",
            ["policyVersion"] = "1.0",
            ["channel"] = "APP",
        };
        change?.Invoke(body);
        return body;
    }

    private HttpClient Client(Guid user)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return client;
    }

    private Task<HttpResponseMessage> RegisterAsync(Guid user, Guid tenant, JsonObject body) => Client(user).PostAsJsonAsync(Url(tenant), body);

    private Task<HttpResponseMessage> ListAsync(Guid user, Guid tenant, Guid person, string query = "") => Client(user).GetAsync($"{Url(tenant)}?subjectPersonId={person}{query}");

    private Task<HttpResponseMessage> RevokeAsync(Guid user, Guid tenant, Guid id) => Client(user).PostAsync($"{Url(tenant)}/{id}/revoke", null);

    private async Task<Guid> RegisteredAsync()
    {
        using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body());
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    private async Task<HttpResponseMessage[]> AtOnceAsync(string lockSql, params Func<Task<HttpResponseMessage>>[] requests)
    {
        await using var connection = new NpgsqlConnection(_db.AdminConnectionString);
        await connection.OpenAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();
        await using (var lockRow = new NpgsqlCommand(lockSql, connection, transaction))
        {
            await lockRow.ExecuteNonQueryAsync();
        }

        Task<HttpResponseMessage>[] running = [.. requests.Select(r => r())];
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (await _db.ScalarAsync<long>("select count(*) from pg_stat_activity where wait_event_type = 'Lock' and query ~ '(data_consents|audit_logs)' and pid <> pg_backend_pid()") < requests.Length)
        {
            await Task.Delay(50, timeout.Token);
        }

        await transaction.CommitAsync();
        return await Task.WhenAll(running);
    }

    private Task<long> SqlAsync(Guid user, Guid tenant, string sql) =>
        _db.ScalarAsync<long>($"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{tenant}'; {sql}", _db.AppApiConnectionString);

    private Task<long> CountAsync(string from) => _db.ScalarAsync<long>($"select count(*) from public.{from}");

    private Task<long> ConsentsAsync() => CountAsync($"data_consents where tenant_id = '{_tenant}'");

    private async Task<string> RowAsync(Guid id) => (await _db.ScalarAsync<string>($"select to_jsonb(c)::text from public.data_consents c where id = '{id}'"))!;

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
            insert into auth.users (id, email) values ('{user}', '{user:N}@consent.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }

    private async Task<Guid> CreatePersonAsync(Guid tenant, string? birthDate)
    {
        var id = Guid.CreateVersion7();
        string date = birthDate is null ? "null" : $"'{birthDate}'";
        await _db.ExecuteAsync($"insert into public.people (id, tenant_id, first_name, last_name, birth_date) values ('{id}', '{tenant}', 'N', 'A', {date})");
        return id;
    }

    private async Task<Guid> CreatePlayerAsync(Guid tenant, string birthDate, Guid guardian, string relationship)
    {
        Guid player = await CreatePersonAsync(tenant, birthDate);
        await _db.ExecuteAsync($"""
            insert into public.players (tenant_id, person_id, status, joined_at) values ('{tenant}', '{player}', 'ACTIVE', '2026-01-01');
            insert into public.guardians (tenant_id, person_id, notify_channel) values ('{tenant}', '{guardian}', 'EMAIL') on conflict do nothing;
            insert into public.guardian_links (tenant_id, guardian_id, player_id, relationship, is_primary) values ('{tenant}', '{guardian}', '{player}', '{relationship}', true);
            """);
        return player;
    }
}
