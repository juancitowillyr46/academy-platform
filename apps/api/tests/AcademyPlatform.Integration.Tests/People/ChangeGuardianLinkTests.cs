using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-02.04: changing the primary guardian and the link data, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class ChangeGuardianLinkTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _admin;
    private Guid _player;
    private Guid _primary;
    private Guid _second;
    private Guid _third;

    public ChangeGuardianLinkTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _admin = await CreateMemberAsync(_tenant, "ADMIN");
        (_player, _primary) = await CreatePlayerAsync(_admin, _tenant, "1088123456", "42123456");
        _second = await LinkAsync(_admin, _tenant, _player, "79123456");
        _third = await LinkAsync(_admin, _tenant, _player, "79654321");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // Criterion 1. Back and forth: the order of the keys must not matter.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    public async Task Changes_the_primary(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);

        foreach (Guid guardian in (Guid[])[_second, _primary, _third, _second, _third, _primary])
        {
            using HttpResponseMessage response = await ChangeAsync(user, _tenant, _player, guardian, Primary());

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal(["guardianId", "isPrimary", "playerId", "receivesNotifications", "relationship"], body.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
            Assert.Equal((_player, guardian), (body.GetProperty("playerId").GetGuid(), body.GetProperty("guardianId").GetGuid()));
            Assert.True(body.GetProperty("isPrimary").GetBoolean());
            Assert.Equal(guardian, await PrimaryAsync());
            Assert.Equal(3, await CountAsync($"guardian_links where player_id = '{_player}'"));
        }
    }

    // Criterion 2.
    [Fact]
    public async Task Changes_only_the_data_sent()
    {
        (await ChangeAsync(_admin, _tenant, _player, _second, new() { ["relationship"] = "UNCLE_AUNT" })).EnsureSuccessStatusCode();
        Assert.Equal(1, await CountAsync($"guardian_links where player_id = '{_player}' and guardian_id = '{_second}' and relationship = 'UNCLE_AUNT' and receives_notifications and not is_primary"));

        (await ChangeAsync(_admin, _tenant, _player, _second, new() { ["receivesNotifications"] = false })).EnsureSuccessStatusCode();
        Assert.Equal(1, await CountAsync($"guardian_links where player_id = '{_player}' and guardian_id = '{_second}' and relationship = 'UNCLE_AUNT' and not receives_notifications and not is_primary"));
        Assert.Equal(_primary, await PrimaryAsync());
    }

    // Criterion 3.
    [Fact]
    public async Task The_current_primary_changes_nothing()
    {
        string before = await LinksAsync(_tenant);
        long logs = await LogsAsync();

        using HttpResponseMessage response = await ChangeAsync(_admin, _tenant, _player, _primary, Primary());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(before, await LinksAsync(_tenant));
        Assert.Equal(logs, await LogsAsync());
    }

    // Criterion 4.
    [Theory]
    [InlineData("STAFF")]
    [InlineData("VIEWER")]
    public async Task Other_roles_cannot_change(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        string before = await LinksAsync(_tenant);

        using HttpResponseMessage response = await ChangeAsync(user, _tenant, _player, _second, Primary());

        await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        Assert.Equal(0, await SqlAsync(user, _tenant, Update(_tenant)));
        Assert.Equal(before, await LinksAsync(_tenant));
        Assert.Equal(3, await SqlAsync(_admin, _tenant, Update(_tenant)));
    }

    // Criterion 5: A cannot read or write B.
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        (Guid playerB, _) = await CreatePlayerAsync(adminB, tenantB, "1088123456", "42123456");
        Guid secondB = await LinkAsync(adminB, tenantB, playerB, "79123456");
        string before = await LinksAsync(tenantB);

        foreach ((Guid tenant, Guid player, Guid guardian) in ((Guid, Guid, Guid)[])[(tenantB, playerB, secondB), (_tenant, playerB, secondB), (_tenant, _player, secondB)])
        {
            using HttpResponseMessage response = await ChangeAsync(_admin, tenant, player, guardian, Primary());
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        Assert.Equal(0, await SqlAsync(_admin, tenantB, Update(tenantB)));
        Assert.Equal(0, await SqlAsync(_admin, _tenant, Update(tenantB)));
        Assert.Equal("42501", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_admin, _tenant, Update(_tenant, $"tenant_id = '{tenantB}'")))).SqlState);
        Assert.Equal(before, await LinksAsync(tenantB));
        Assert.Equal(_primary, await PrimaryAsync());
    }

    // Criterion 6.
    [Fact]
    public async Task An_unknown_link_is_not_found()
    {
        (_, Guid other) = await CreatePlayerAsync(_admin, _tenant, "222", "333");
        string before = await LinksAsync(_tenant);

        foreach ((Guid player, Guid guardian) in ((Guid, Guid)[])[(Guid.CreateVersion7(), _second), (_player, Guid.CreateVersion7()), (_player, other)])
        {
            using HttpResponseMessage response = await ChangeAsync(_admin, _tenant, player, guardian, Primary());
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        Assert.Equal(before, await LinksAsync(_tenant));
    }

    // Criteria 7 and 8.
    [Theory]
    [InlineData("""{"isPrimary":false}""", "isPrimary")]
    [InlineData("""{"relationship":"SELF"}""", "relationship")]
    [InlineData("{}", "body")]
    public async Task Invalid_data(string json, string field)
    {
        string before = await LinksAsync(_tenant);

        using HttpResponseMessage response = await ChangeAsync(_admin, _tenant, _player, _second, JsonNode.Parse(json)!.AsObject());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
        Assert.Contains(field, body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
        Assert.Equal(before, await LinksAsync(_tenant));
    }

    // Criterion 7: a value outside the list fails when the JSON is read, so the field is not named.
    [Fact]
    public async Task An_unknown_relationship_is_rejected()
    {
        string before = await LinksAsync(_tenant);

        using HttpResponseMessage response = await ChangeAsync(_admin, _tenant, _player, _second, new() { ["relationship"] = "COUSIN" });

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
        Assert.Equal(before, await LinksAsync(_tenant));
    }

    // Criterion 8.
    [Fact]
    public async Task Self_is_not_removed()
    {
        (Guid own, _) = await CreatePlayerAsync(_admin, _tenant, "555", null, "1990-01-01");
        string before = await LinksAsync(_tenant);

        using HttpResponseMessage response = await ChangeAsync(_admin, _tenant, own, own, new() { ["relationship"] = "OTHER" });

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
        Assert.Equal(before, await LinksAsync(_tenant));
    }

    // Criterion 9.
    [Fact]
    public async Task A_known_minor_is_not_made_primary()
    {
        await _db.ExecuteAsync($"update public.people set birth_date = '2015-01-01' where id = '{_second}'");

        using HttpResponseMessage response = await ChangeAsync(_admin, _tenant, _player, _second, Primary());

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
        Assert.Equal(_primary, await PrimaryAsync());
    }

    // Criterion 10. An open transaction holds the links until both requests have read them and are waiting.
    [Fact]
    public async Task Two_changes_at_once_keep_one_primary()
    {
        await using var connection = new NpgsqlConnection(_db.AdminConnectionString);
        await connection.OpenAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();
        await using (var lockRows = new NpgsqlCommand($"select 1 from public.guardian_links where player_id = '{_player}' for update", connection, transaction))
        {
            await lockRows.ExecuteNonQueryAsync();
        }

        Task<HttpResponseMessage>[] running = [.. new[] { _second, _third }.Select(g => ChangeAsync(_admin, _tenant, _player, g, Primary()))];
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (await _db.ScalarAsync<long>("select count(*) from pg_stat_activity where wait_event_type = 'Lock' and query ~ 'UPDATE guardian_links' and pid <> pg_backend_pid()") < running.Length)
        {
            await Task.Delay(50, timeout.Token);
        }

        await transaction.CommitAsync();
        HttpResponseMessage[] responses = await Task.WhenAll(running);

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        // The log ids follow the order of the saves: the last one to save wins.
        Guid last = await _db.ScalarAsync<Guid>($"select (changes->'after'->>'guardian_id')::uuid from public.audit_logs where tenant_id = '{_tenant}' and action = 'UPDATE' and changes->'after'->>'is_primary' = 'true' order by id desc limit 1");
        Assert.Equal(last, await PrimaryAsync());
        Assert.Contains(last, (Guid[])[_second, _third]);
    }

    // Criterion 11.
    [Fact]
    public async Task A_failure_changes_nothing()
    {
        string before = await LinksAsync(_tenant);
        long logs = await LogsAsync();
        string name = $"test_fail_{_tenant:N}";
        await _db.ExecuteAsync($"""
            create function public.{name}() returns trigger language plpgsql as $$ begin if new.tenant_id = '{_tenant}' and new.is_primary then raise exception 'test'; end if; return new; end $$;
            create trigger {name} before update on public.guardian_links for each row execute function public.{name}();
            """);
        try
        {
            using HttpResponseMessage response = await ChangeAsync(_admin, _tenant, _player, _second, Primary());

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.Equal(before, await LinksAsync(_tenant));
            Assert.Equal(logs, await LogsAsync());
        }
        finally
        {
            await _db.ExecuteAsync($"drop trigger {name} on public.guardian_links; drop function public.{name}()");
        }
    }

    // Criterion 12.
    [Fact]
    public async Task The_audit_log_says_which_links_changed()
    {
        (await ChangeAsync(_admin, _tenant, _player, _second, Primary())).EnsureSuccessStatusCode();

        string logs = $"audit_logs where tenant_id = '{_tenant}' and action = 'UPDATE'";
        Assert.Equal(2, await CountAsync(logs));
        foreach ((Guid guardian, string before, string after) in ((Guid, string, string)[])[(_primary, "true", "false"), (_second, "false", "true")])
        {
            Assert.Equal(1, await CountAsync($$"""
                {{logs}} and entity = 'guardian_links' and user_id = '{{_admin}}' and created_at is not null and changes = '{
                  "before": {"guardian_id": "{{guardian}}", "player_id": "{{_player}}", "is_primary": {{before}} },
                  "after": {"guardian_id": "{{guardian}}", "player_id": "{{_player}}", "is_primary": {{after}} } }'::jsonb
                """));
        }
    }

    // [Int] HU-02.13 criterion 4: notifications cannot be turned on for a guardian without a phone.
    [Fact]
    public async Task Notifications_need_the_guardian_phone()
    {
        await _db.ExecuteAsync($"""
            update public.people set phone = null where id = '{_second}';
            update public.guardian_links set receives_notifications = false where guardian_id = '{_second}';
            """);
        string before = await LinksAsync(_tenant);

        using HttpResponseMessage response = await ChangeAsync(_admin, _tenant, _player, _second, new JsonObject { ["receivesNotifications"] = true });

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "GUARDIAN_PHONE_REQUIRED");
        Assert.Equal(before, await LinksAsync(_tenant));
    }

    // Contract: 401.
    [Fact]
    public async Task A_session_is_required()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage response = await client.PatchAsJsonAsync(Url(_tenant, _player, _second), Primary());

        await AssertProblemAsync(response, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
    }

    private static string Url(Guid tenant, Guid player, Guid guardian) => $"/api/v1/tenants/{tenant}/players/{player}/guardians/{guardian}";

    private static JsonObject Primary() => new() { ["isPrimary"] = true };

    private static string Update(Guid tenant, string set = "receives_notifications = not receives_notifications") =>
        $"with u as (update public.guardian_links set {set} where tenant_id = '{tenant}' returning 1) select count(*) from u";

    private async Task<HttpResponseMessage> ChangeAsync(Guid user, Guid tenant, Guid player, Guid guardian, JsonObject body)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return await client.PatchAsJsonAsync(Url(tenant, player, guardian), body);
    }

    private async Task<Guid> LinkAsync(Guid user, Guid tenant, Guid player, string document) =>
        await GuardianOfAsync(await PostAsync(user, $"/api/v1/tenants/{tenant}/players/{player}/guardians", new JsonObject
        {
            ["firstName"] = "Andrés",
            ["lastName"] = "Pérez",
            ["documentType"] = "CC",
            ["documentNumber"] = document,
            ["phone"] = $"+578{document.PadLeft(9, '0')}",
            ["relationship"] = "FATHER",
        }));

    // Fails if there is not exactly one.
    private async Task<Guid> PrimaryAsync()
    {
        Assert.Equal(1, await CountAsync($"guardian_links where player_id = '{_player}' and is_primary"));
        return await _db.ScalarAsync<Guid>($"select guardian_id from public.guardian_links where player_id = '{_player}' and is_primary");
    }

    private async Task<string> LinksAsync(Guid tenant) =>
        (await _db.ScalarAsync<string>($"select string_agg(to_jsonb(l)::text, '|' order by guardian_id, player_id) from public.guardian_links l where tenant_id = '{tenant}'"))!;

    private Task<long> LogsAsync() => CountAsync($"audit_logs where tenant_id = '{_tenant}'");

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private static async Task<Guid> GuardianOfAsync(HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        response.Dispose();
        return body.GetProperty("guardianId").GetGuid();
    }

    private async Task<HttpResponseMessage> PostAsync(Guid user, string url, JsonObject body)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return await client.PostAsJsonAsync(url, body);
    }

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
            insert into auth.users (id, email) values ('{user}', '{user:N}@people.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }

    // Without a guardian document, the player is their own guardian.
    private async Task<(Guid Player, Guid Guardian)> CreatePlayerAsync(Guid user, Guid tenant, string document, string? guardianDocument, string birthDate = "2016-05-14")
    {
        using HttpResponseMessage response = await PostAsync(user, $"/api/v1/tenants/{tenant}/players", new JsonObject
        {
            ["player"] = new JsonObject { ["firstName"] = "Juan", ["lastName"] = "Pérez", ["documentType"] = "TI", ["documentNumber"] = document, ["birthDate"] = birthDate, ["phone"] = guardianDocument is null ? $"+57{document.PadLeft(10, '0')}" : null },
            ["guardian"] = guardianDocument is null ? null : new JsonObject { ["firstName"] = "María", ["lastName"] = "Gómez", ["documentType"] = "CC", ["documentNumber"] = guardianDocument, ["phone"] = guardianDocument == "42123456" ? "+573101234567" : $"+57{guardianDocument.PadLeft(10, '0')}" },
            ["relationship"] = guardianDocument is null ? "SELF" : "MOTHER",
        });
        response.EnsureSuccessStatusCode();
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return (body.GetProperty("playerId").GetGuid(), body.GetProperty("guardianId").GetGuid());
    }

    private Task<long> SqlAsync(Guid user, Guid tenant, string sql) =>
        _db.ScalarAsync<long>($"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{tenant}'; {sql}", _db.AppApiConnectionString);

    private Task<long> CountAsync(string from) => _db.ScalarAsync<long>($"select count(*) from public.{from}");
}
