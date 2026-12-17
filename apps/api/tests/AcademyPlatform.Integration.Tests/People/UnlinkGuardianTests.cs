using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-02.09: unlinking a guardian from a player, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class UnlinkGuardianTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _admin;
    private Guid _player;
    private Guid _primary;
    private Guid _second;

    public UnlinkGuardianTests(DatabaseFixture db)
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
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // Criterion 1.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    public async Task Unlinks_a_guardian(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        (Guid sibling, _) = await CreatePlayerAsync(_admin, _tenant, "222", "333");
        Assert.Equal(_second, await LinkAsync(_admin, _tenant, sibling, "79123456"));

        using HttpResponseMessage response = await UnlinkAsync(user, _tenant, _player, _second);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(0, await CountAsync($"guardian_links where player_id = '{_player}' and guardian_id = '{_second}'"));
        Assert.Equal(1, await CountAsync($"guardian_links where player_id = '{sibling}' and guardian_id = '{_second}'"));
        Assert.Equal(1, await CountAsync($"guardians where person_id = '{_second}' and deleted_at is null"));
        Assert.Equal(1, await CountAsync($"people where id = '{_second}' and deleted_at is null"));
        Assert.Equal(_primary, await PrimaryAsync());
        JsonElement profile = await Client(user).GetFromJsonAsync<JsonElement>($"/api/v1/tenants/{_tenant}/players/{_player}");
        Assert.Equal([_primary], profile.GetProperty("guardians").EnumerateArray().Select(g => g.GetProperty("id").GetGuid()));
    }

    // Criterion 2.
    [Fact]
    public async Task The_primary_is_not_unlinked()
    {
        string before = await LinksAsync(_tenant);

        using HttpResponseMessage response = await UnlinkAsync(_admin, _tenant, _player, _primary);

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "GUARDIAN_IS_PRIMARY");
        Assert.Equal(before, await LinksAsync(_tenant));
    }

    // Criterion 3.
    [Fact]
    public async Task Active_consents_block_the_unlink()
    {
        Guid consent = await ConsentAsync(_player, _second);
        string before = await LinksAsync(_tenant);

        using HttpResponseMessage blocked = await UnlinkAsync(_admin, _tenant, _player, _second);

        await AssertProblemAsync(blocked, HttpStatusCode.Conflict, "GUARDIAN_HAS_CONSENTS");
        Assert.Equal(before, await LinksAsync(_tenant));

        (await Client(_admin).PostAsync($"/api/v1/tenants/{_tenant}/consents/{consent}/revoke", null)).EnsureSuccessStatusCode();
        using HttpResponseMessage revoked = await UnlinkAsync(_admin, _tenant, _player, _second);
        Assert.Equal(HttpStatusCode.NoContent, revoked.StatusCode);

        (Guid sibling, _) = await CreatePlayerAsync(_admin, _tenant, "222", "333");
        Guid third = await LinkAsync(_admin, _tenant, _player, "79654321");
        Assert.Equal(third, await LinkAsync(_admin, _tenant, sibling, "79654321"));
        await ConsentAsync(sibling, third);
        using HttpResponseMessage otherPlayer = await UnlinkAsync(_admin, _tenant, _player, third);
        Assert.Equal(HttpStatusCode.NoContent, otherPlayer.StatusCode);
    }

    // Criterion 4.
    [Theory]
    [InlineData("STAFF")]
    [InlineData("VIEWER")]
    public async Task Other_roles_cannot_unlink(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        string before = await LinksAsync(_tenant);

        using HttpResponseMessage response = await UnlinkAsync(user, _tenant, _player, _second);

        await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        Assert.Equal(0, await SqlAsync(user, _tenant, Delete(_tenant)));
        Assert.Equal(before, await LinksAsync(_tenant));
        Assert.Equal(1, await SqlAsync(_admin, _tenant, Delete(_tenant, $"and guardian_id = '{_second}'")));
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
            using HttpResponseMessage response = await UnlinkAsync(_admin, tenant, player, guardian);
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        Assert.Equal(0, await SqlAsync(_admin, tenantB, Delete(tenantB)));
        Assert.Equal(0, await SqlAsync(_admin, _tenant, Delete(tenantB)));
        Assert.Equal(before, await LinksAsync(tenantB));
        Assert.Equal(2, await CountAsync($"guardian_links where player_id = '{_player}'"));
    }

    // Criterion 6.
    [Fact]
    public async Task An_unknown_link_is_not_found()
    {
        (_, Guid other) = await CreatePlayerAsync(_admin, _tenant, "222", "333");
        (await UnlinkAsync(_admin, _tenant, _player, _second)).EnsureSuccessStatusCode();
        string before = await LinksAsync(_tenant);

        foreach ((Guid player, Guid guardian) in ((Guid, Guid)[])[(Guid.CreateVersion7(), _primary), (_player, Guid.CreateVersion7()), (_player, other), (_player, _second)])
        {
            using HttpResponseMessage response = await UnlinkAsync(_admin, _tenant, player, guardian);
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        Assert.Equal(before, await LinksAsync(_tenant));
    }

    // Criterion 7. The links stay locked until both requests have read them and are waiting.
    [Fact]
    public async Task Unlinking_and_making_primary_at_once_keep_one_primary()
    {
        HttpResponseMessage[] responses = await AtOnceAsync(
            $"select 1 from public.guardian_links where player_id = '{_player}' for update",
            "(UPDATE|DELETE FROM) guardian_links",
            () => UnlinkAsync(_admin, _tenant, _player, _second),
            () => Client(_admin).PatchAsJsonAsync(Url(_tenant, _player, _second), new JsonObject { ["isPrimary"] = true }));

        Guid primary = await PrimaryAsync();
        bool linked = await CountAsync($"guardian_links where player_id = '{_player}' and guardian_id = '{_second}'") == 1;
        Assert.Equal(linked, primary == _second);
        Assert.Equal(linked ? [HttpStatusCode.OK, HttpStatusCode.Conflict] : [HttpStatusCode.NoContent, HttpStatusCode.NotFound], responses.Select(r => r.StatusCode).Order());
    }

    // Criterion 8. The academy row holds the inserts until both requests have read and are waiting.
    [Fact]
    public async Task Unlinking_and_consenting_at_once_leave_no_stray_consent()
    {
        HttpResponseMessage[] responses = await AtOnceAsync(
            $"select 1 from public.tenants where id = '{_tenant}' for update",
            "(guardian_links|data_consents|audit_logs)",
            () => UnlinkAsync(_admin, _tenant, _player, _second),
            () => Client(_admin).PostAsJsonAsync($"/api/v1/tenants/{_tenant}/consents", ConsentBody(_player, _second)));

        bool linked = await CountAsync($"guardian_links where player_id = '{_player}' and guardian_id = '{_second}'") == 1;
        long consents = await CountAsync($"data_consents where subject_person_id = '{_player}' and granted_by_person_id = '{_second}' and revoked_at is null");
        Assert.True(linked || consents == 0, $"Unlinked with {consents} active consent(s).");
        Assert.Equal(linked ? [HttpStatusCode.Created, HttpStatusCode.Conflict] : [HttpStatusCode.NoContent, HttpStatusCode.Conflict], responses.Select(r => r.StatusCode).Order());
    }

    // Criterion 9.
    [Fact]
    public async Task An_unlinked_guardian_can_be_linked_again()
    {
        (await UnlinkAsync(_admin, _tenant, _player, _second)).EnsureSuccessStatusCode();

        Assert.Equal(_second, await LinkAsync(_admin, _tenant, _player, "79123456"));
    }

    // Criterion 10.
    [Fact]
    public async Task A_failure_changes_nothing()
    {
        string before = await LinksAsync(_tenant);
        long logs = await LogsAsync();
        string name = $"test_fail_{_tenant:N}";
        await _db.ExecuteAsync($"""
            create function public.{name}() returns trigger language plpgsql as $$ begin if old.tenant_id = '{_tenant}' then raise exception 'test'; end if; return old; end $$;
            create trigger {name} before delete on public.guardian_links for each row execute function public.{name}();
            """);
        try
        {
            using HttpResponseMessage response = await UnlinkAsync(_admin, _tenant, _player, _second);

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.Equal(before, await LinksAsync(_tenant));
            Assert.Equal(logs, await LogsAsync());
        }
        finally
        {
            await _db.ExecuteAsync($"drop trigger {name} on public.guardian_links; drop function public.{name}()");
        }
    }

    // Criterion 11.
    [Fact]
    public async Task The_audit_log_keeps_the_whole_link()
    {
        (await UnlinkAsync(_admin, _tenant, _player, _second)).EnsureSuccessStatusCode();

        string logs = $"audit_logs where tenant_id = '{_tenant}' and action = 'DELETE'";
        Assert.Equal(1, await CountAsync(logs));
        Assert.Equal(1, await CountAsync($$"""
            {{logs}} and entity = 'guardian_links' and user_id = '{{_admin}}' and created_at is not null and changes->'after' = 'null'::jsonb
              and changes->'before' @> '{"guardian_id": "{{_second}}", "player_id": "{{_player}}", "relationship": "FATHER", "is_primary": false}'::jsonb
            """));
        string text = (await _db.ScalarAsync<string>($"select changes::text from public.{logs}"))!;
        foreach (string value in (string[])["Andr", "rez", "79123456", "3109999999"])
        {
            Assert.DoesNotContain(value, text, StringComparison.Ordinal);
        }
    }

    // Contract: 401.
    [Fact]
    public async Task A_session_is_required()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage response = await client.DeleteAsync(Url(_tenant, _player, _second));

        await AssertProblemAsync(response, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
    }

    private static string Url(Guid tenant, Guid player, Guid guardian) => $"/api/v1/tenants/{tenant}/players/{player}/guardians/{guardian}";

    private static string Delete(Guid tenant, string and = "") =>
        $"with d as (delete from public.guardian_links where tenant_id = '{tenant}' and not is_primary {and} returning 1) select count(*) from d";

    private static JsonObject ConsentBody(Guid subject, Guid grantor) => new()
    {
        ["subjectPersonId"] = subject.ToString(),
        ["grantedByPersonId"] = grantor.ToString(),
        ["purpose"] = "GENERAL",
        ["policyVersion"] = "1.0",
        ["channel"] = "APP",
    };

    private HttpClient Client(Guid user)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return client;
    }

    private Task<HttpResponseMessage> UnlinkAsync(Guid user, Guid tenant, Guid player, Guid guardian) => Client(user).DeleteAsync(Url(tenant, player, guardian));

    private async Task<Guid> ConsentAsync(Guid subject, Guid grantor)
    {
        using HttpResponseMessage response = await Client(_admin).PostAsJsonAsync($"/api/v1/tenants/{_tenant}/consents", ConsentBody(subject, grantor));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    private async Task<HttpResponseMessage[]> AtOnceAsync(string lockSql, string waitingQuery, params Func<Task<HttpResponseMessage>>[] requests)
    {
        await using var connection = new NpgsqlConnection(_db.AdminConnectionString);
        await connection.OpenAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();
        await using (var lockRows = new NpgsqlCommand(lockSql, connection, transaction))
        {
            await lockRows.ExecuteNonQueryAsync();
        }

        Task<HttpResponseMessage>[] running = [.. requests.Select(r => r())];
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (await _db.ScalarAsync<long>($"select count(*) from pg_stat_activity where wait_event_type = 'Lock' and query ~ '{waitingQuery}' and pid <> pg_backend_pid()") < requests.Length)
        {
            await Task.Delay(50, timeout.Token);
        }

        await transaction.CommitAsync();
        return await Task.WhenAll(running);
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
