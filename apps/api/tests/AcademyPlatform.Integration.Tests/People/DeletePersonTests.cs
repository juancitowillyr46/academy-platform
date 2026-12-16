using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-02.11: deleting a player or a guardian, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class DeletePersonTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _admin;
    private Guid _player;
    private Guid _mother;

    public DeletePersonTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _admin = await CreateMemberAsync(_tenant, "ADMIN");
        (_player, _mother) = await CreatePlayerAsync(_admin, _tenant, "1088123456", "42123456");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // Criterion 1.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    public async Task Deletes_a_player(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        Guid second = await LinkAsync(_tenant, _player, "79123456");

        using HttpResponseMessage response = await DeletePlayerAsync(user, _tenant, _player);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(0, await CountAsync($"guardian_links where player_id = '{_player}'"));
        Assert.Equal(1, await CountAsync($"players where person_id = '{_player}' and deleted_at is not null and deleted_by = '{user}'"));
        Assert.Equal(1, await CountAsync($"people where id = '{_player}' and deleted_at is not null and first_name = 'Juan'"));
        using HttpResponseMessage profile = await Client(user).GetAsync($"/api/v1/tenants/{_tenant}/players/{_player}");
        await AssertProblemAsync(profile, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        JsonElement search = await Client(user).GetFromJsonAsync<JsonElement>($"/api/v1/tenants/{_tenant}/players");
        Assert.Equal(0, search.GetProperty("totalCount").GetInt32());
        Assert.Equal(2, await CountAsync($"guardians where person_id in ('{_mother}', '{second}') and deleted_at is not null"));
    }

    // Criterion 2.
    [Fact]
    public async Task Guardians_left_without_players_are_deleted_with_the_player()
    {
        (Guid sibling, _) = await CreatePlayerAsync(_admin, _tenant, "222", "333");
        Guid shared = await LinkAsync(_tenant, _player, "79123456");
        Assert.Equal(shared, await LinkAsync(_tenant, sibling, "79123456"));
        (Guid adultPlayer, _) = await CreatePlayerAsync(_admin, _tenant, "1000000001", "444", "1990-01-01");
        Assert.Equal(adultPlayer, await LinkAsync(_tenant, _player, "1000000001", "TI"));
        Guid consenting = await LinkAsync(_tenant, _player, "79654321");
        await ConsentAsync(consenting, consenting);

        (await DeletePlayerAsync(_admin, _tenant, _player)).EnsureSuccessStatusCode();

        Assert.Equal(1, await CountAsync($"guardians where person_id = '{_mother}' and deleted_at is not null"));
        Assert.Equal(1, await CountAsync($"people where id = '{_mother}' and deleted_at is not null"));
        foreach (Guid kept in (Guid[])[shared, adultPlayer, consenting])
        {
            Assert.Equal(1, await CountAsync($"guardians where person_id = '{kept}' and deleted_at is null"));
            Assert.Equal(1, await CountAsync($"people where id = '{kept}' and deleted_at is null"));
        }

        Assert.Equal(1, await CountAsync($"players where person_id = '{adultPlayer}' and deleted_at is null"));
        Assert.Equal(1, await CountAsync($"guardian_links where player_id = '{sibling}' and guardian_id = '{shared}'"));
    }

    // Criterion 3.
    [Fact]
    public async Task Active_consents_block_deleting_a_player()
    {
        Guid consent = await ConsentAsync(_player, _mother);
        string before = await SnapshotAsync(_tenant);

        using HttpResponseMessage blocked = await DeletePlayerAsync(_admin, _tenant, _player);

        await AssertProblemAsync(blocked, HttpStatusCode.Conflict, "PLAYER_HAS_CONSENTS");
        Assert.Equal(before, await SnapshotAsync(_tenant));

        (await Client(_admin).PostAsync($"/api/v1/tenants/{_tenant}/consents/{consent}/revoke", null)).EnsureSuccessStatusCode();
        using HttpResponseMessage revoked = await DeletePlayerAsync(_admin, _tenant, _player);
        Assert.Equal(HttpStatusCode.NoContent, revoked.StatusCode);
    }

    // Criterion 4.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    public async Task Deletes_a_guardian_without_players(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        Guid second = await UnlinkedGuardianAsync("79123456");

        using HttpResponseMessage response = await DeleteGuardianAsync(user, _tenant, second);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(1, await CountAsync($"guardians where person_id = '{second}' and deleted_at is not null and deleted_by = '{user}'"));
        Assert.Equal(1, await CountAsync($"people where id = '{second}' and deleted_at is not null"));
        Assert.Equal(1, await CountAsync($"players where person_id = '{_player}' and deleted_at is null"));
    }

    // Criterion 5.
    [Fact]
    public async Task A_guardian_in_use_is_not_deleted()
    {
        Guid second = await UnlinkedGuardianAsync("79123456");
        await ConsentAsync(second, second);
        string before = await SnapshotAsync(_tenant);

        using HttpResponseMessage linked = await DeleteGuardianAsync(_admin, _tenant, _mother);
        using HttpResponseMessage consenting = await DeleteGuardianAsync(_admin, _tenant, second);

        await AssertProblemAsync(linked, HttpStatusCode.Conflict, "GUARDIAN_IN_USE");
        await AssertProblemAsync(consenting, HttpStatusCode.Conflict, "GUARDIAN_HAS_CONSENTS");
        Assert.Equal(before, await SnapshotAsync(_tenant));
    }

    // Criterion 6.
    [Fact]
    public async Task A_person_with_the_other_role_is_not_deleted()
    {
        (Guid adult, _) = await CreatePlayerAsync(_admin, _tenant, "1000000001", null, "1990-01-01");
        Assert.Equal(adult, await LinkAsync(_tenant, _player, "1000000001", "TI"));
        (Guid grown, _) = await CreatePlayerAsync(_admin, _tenant, "1000000002", "444", "2000-01-01");
        Assert.Equal(grown, await LinkAsync(_tenant, _player, "1000000002", "TI"));
        (await Client(_admin).DeleteAsync($"/api/v1/tenants/{_tenant}/players/{_player}/guardians/{grown}")).EnsureSuccessStatusCode();
        string before = await SnapshotAsync(_tenant);

        using HttpResponseMessage player = await DeletePlayerAsync(_admin, _tenant, adult);
        using HttpResponseMessage guardian = await DeleteGuardianAsync(_admin, _tenant, grown);

        await AssertProblemAsync(player, HttpStatusCode.Conflict, "PERSON_HAS_OTHER_ROLE");
        await AssertProblemAsync(guardian, HttpStatusCode.Conflict, "PERSON_HAS_OTHER_ROLE");
        Assert.Equal(before, await SnapshotAsync(_tenant));
    }

    // Criterion 7.
    [Theory]
    [InlineData("STAFF")]
    [InlineData("VIEWER")]
    public async Task Other_roles_cannot_delete(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        Guid second = await UnlinkedGuardianAsync("79123456");
        string before = await SnapshotAsync(_tenant);

        using HttpResponseMessage player = await DeletePlayerAsync(user, _tenant, _player);
        using HttpResponseMessage guardian = await DeleteGuardianAsync(user, _tenant, second);

        await AssertProblemAsync(player, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        await AssertProblemAsync(guardian, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        Assert.Equal(0, await SqlAsync(user, _tenant, SoftDelete(_tenant)));
        Assert.Equal(before, await SnapshotAsync(_tenant));
        Assert.Equal(1, await SqlAsync(_admin, _tenant, SoftDelete(_tenant, $"and person_id = '{second}'")));
    }

    // Criterion 8: A cannot read or write B.
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        (Guid playerB, Guid motherB) = await CreatePlayerAsync(adminB, tenantB, "1088123456", "42123456");
        string before = await SnapshotAsync(tenantB);

        foreach (Guid tenant in (Guid[])[tenantB, _tenant])
        {
            using HttpResponseMessage player = await DeletePlayerAsync(_admin, tenant, playerB);
            using HttpResponseMessage guardian = await DeleteGuardianAsync(_admin, tenant, motherB);
            await AssertProblemAsync(player, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
            await AssertProblemAsync(guardian, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        Assert.Equal(0, await SqlAsync(_admin, tenantB, SoftDelete(tenantB)));
        Assert.Equal(0, await SqlAsync(_admin, _tenant, SoftDelete(tenantB)));
        Assert.Equal(before, await SnapshotAsync(tenantB));
    }

    // Criterion 9.
    [Fact]
    public async Task Missing_or_deleted_people_are_not_found()
    {
        Guid second = await UnlinkedGuardianAsync("79123456");
        (Guid other, _) = await CreatePlayerAsync(_admin, _tenant, "222", "333");
        (await DeleteGuardianAsync(_admin, _tenant, second)).EnsureSuccessStatusCode();
        (await DeletePlayerAsync(_admin, _tenant, other)).EnsureSuccessStatusCode();
        string before = await SnapshotAsync(_tenant);

        foreach (Guid player in (Guid[])[Guid.CreateVersion7(), other, _mother])
        {
            using HttpResponseMessage response = await DeletePlayerAsync(_admin, _tenant, player);
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        foreach (Guid guardian in (Guid[])[Guid.CreateVersion7(), second, _player])
        {
            using HttpResponseMessage response = await DeleteGuardianAsync(_admin, _tenant, guardian);
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        Assert.Equal(before, await SnapshotAsync(_tenant));
    }

    // Criterion 10.
    [Fact]
    public async Task A_deleted_document_can_be_registered_again()
    {
        (await DeletePlayerAsync(_admin, _tenant, _player)).EnsureSuccessStatusCode();

        (Guid player, Guid mother) = await CreatePlayerAsync(_admin, _tenant, "1088123456", "42123456");

        Assert.NotEqual(_player, player);
        Assert.NotEqual(_mother, mother);
    }

    // Criterion 10 (HU-02.03 side): a new guardian with a deleted guardian's document is a new person.
    [Fact]
    public async Task A_deleted_guardian_document_can_be_linked_again()
    {
        Guid second = await UnlinkedGuardianAsync("79123456");
        (await DeleteGuardianAsync(_admin, _tenant, second)).EnsureSuccessStatusCode();

        Assert.NotEqual(second, await LinkAsync(_tenant, _player, "79123456"));
    }

    // Criterion 11. The academy row holds the writes until both requests have read and are waiting.
    [Fact]
    public async Task Deleting_and_linking_a_player_at_once_leave_no_link_to_a_deleted_person()
    {
        Guid second = await UnlinkedGuardianAsync("79123456");

        HttpResponseMessage[] responses = await AtOnceAsync(
            $"select 1 from public.tenants where id = '{_tenant}' for update",
            "(guardian_links|players|people|guardians|audit_logs)",
            () => DeletePlayerAsync(_admin, _tenant, _player),
            () => Client(_admin).PostAsJsonAsync($"/api/v1/tenants/{_tenant}/players/{_player}/guardians", ExistingGuardian(second)));

        await AssertNoLinkToDeletedAsync();
        Assert.Equal(1, await CountAsync($"players where person_id = '{_player}' and deleted_at is not null"));
        Assert.Contains(responses.Select(r => r.StatusCode).Order().ToArray(), (HttpStatusCode[][])[[HttpStatusCode.Created, HttpStatusCode.NoContent], [HttpStatusCode.NoContent, HttpStatusCode.NotFound]]);
    }

    // Criterion 11, guardian side.
    [Fact]
    public async Task Deleting_and_linking_a_guardian_at_once_leave_no_link_to_a_deleted_person()
    {
        Guid second = await UnlinkedGuardianAsync("79123456");

        HttpResponseMessage[] responses = await AtOnceAsync(
            $"select 1 from public.tenants where id = '{_tenant}' for update",
            "(guardian_links|people|guardians|audit_logs)",
            () => DeleteGuardianAsync(_admin, _tenant, second),
            () => Client(_admin).PostAsJsonAsync($"/api/v1/tenants/{_tenant}/players/{_player}/guardians", ExistingGuardian(second)));

        await AssertNoLinkToDeletedAsync();
        bool linked = await CountAsync($"guardian_links where player_id = '{_player}' and guardian_id = '{second}'") == 1;
        Assert.Equal(linked ? [HttpStatusCode.Created, HttpStatusCode.Conflict] : [HttpStatusCode.NoContent, HttpStatusCode.NotFound], responses.Select(r => r.StatusCode).Order());
    }

    // Criterion 12.
    [Fact]
    public async Task Deleting_and_consenting_at_once_leave_no_consent_of_a_deleted_player()
    {
        HttpResponseMessage[] responses = await AtOnceAsync(
            $"select 1 from public.tenants where id = '{_tenant}' for update",
            "(guardian_links|players|people|guardians|data_consents|audit_logs)",
            () => DeletePlayerAsync(_admin, _tenant, _player),
            () => Client(_admin).PostAsJsonAsync($"/api/v1/tenants/{_tenant}/consents", ConsentBody(_player, _mother)));

        bool deleted = await CountAsync($"players where person_id = '{_player}' and deleted_at is not null") == 1;
        long consents = await CountAsync($"data_consents where subject_person_id = '{_player}' and revoked_at is null");
        Assert.Equal(deleted ? 0 : 1, consents);
        Assert.Equal(deleted ? [HttpStatusCode.NoContent, HttpStatusCode.NotFound] : [HttpStatusCode.Created, HttpStatusCode.Conflict], responses.Select(r => r.StatusCode).Order());
    }

    // Criterion 13.
    [Fact]
    public async Task A_failure_changes_nothing()
    {
        string before = await SnapshotAsync(_tenant);
        long logs = await CountAsync($"audit_logs where tenant_id = '{_tenant}'");
        string name = $"test_fail_{_tenant:N}";
        await _db.ExecuteAsync($"""
            create function public.{name}() returns trigger language plpgsql as $$ begin if new.tenant_id = '{_tenant}' and new.deleted_at is not null then raise exception 'test'; end if; return new; end $$;
            create trigger {name} before update on public.people for each row execute function public.{name}();
            """);
        try
        {
            using HttpResponseMessage response = await DeletePlayerAsync(_admin, _tenant, _player);

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.Equal(before, await SnapshotAsync(_tenant));
            Assert.Equal(logs, await CountAsync($"audit_logs where tenant_id = '{_tenant}'"));
        }
        finally
        {
            await _db.ExecuteAsync($"drop trigger {name} on public.people; drop function public.{name}()");
        }
    }

    // Criterion 14.
    [Fact]
    public async Task The_audit_log_keeps_who_and_when_without_personal_data()
    {
        (await DeletePlayerAsync(_admin, _tenant, _player)).EnsureSuccessStatusCode();

        string logs = $"audit_logs where tenant_id = '{_tenant}' and action = 'DELETE' and user_id = '{_admin}' and created_at is not null";
        foreach ((string entity, Guid id) in ((string, Guid)[])[("players", _player), ("people", _player), ("guardians", _mother), ("people", _mother)])
        {
            Assert.Equal(1, await CountAsync($"{logs} and entity = '{entity}' and entity_id = '{id}'"));
        }

        Assert.Equal(1, await CountAsync($"{logs} and entity = 'guardian_links'"));
        string text = (await _db.ScalarAsync<string>($"select string_agg(changes::text, '|') from public.{logs}"))!;
        foreach (string value in (string[])["Juan", "rez", "María", "1088123456", "42123456", "3101234567"])
        {
            Assert.DoesNotContain(value, text, StringComparison.Ordinal);
        }
    }

    // Contract: 401.
    [Fact]
    public async Task A_session_is_required()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage player = await client.DeleteAsync($"/api/v1/tenants/{_tenant}/players/{_player}");
        using HttpResponseMessage guardian = await client.DeleteAsync($"/api/v1/tenants/{_tenant}/guardians/{_mother}");

        await AssertProblemAsync(player, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
        await AssertProblemAsync(guardian, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
    }

    private static string SoftDelete(Guid tenant, string and = "") =>
        $"with d as (update public.guardians set deleted_at = now() where tenant_id = '{tenant}' {and} returning 1) select count(*) from d";

    private static JsonObject ExistingGuardian(Guid guardian) => new() { ["existingGuardianId"] = guardian.ToString(), ["relationship"] = "FATHER" };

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

    private Task<HttpResponseMessage> DeletePlayerAsync(Guid user, Guid tenant, Guid player) => Client(user).DeleteAsync($"/api/v1/tenants/{tenant}/players/{player}");

    private Task<HttpResponseMessage> DeleteGuardianAsync(Guid user, Guid tenant, Guid guardian) => Client(user).DeleteAsync($"/api/v1/tenants/{tenant}/guardians/{guardian}");

    private async Task AssertNoLinkToDeletedAsync() =>
        Assert.Equal(0, await CountAsync($"""
            guardian_links l where l.tenant_id = '{_tenant}'
              and (exists (select 1 from public.players p where p.person_id = l.player_id and p.deleted_at is not null)
                or exists (select 1 from public.guardians g where g.person_id = l.guardian_id and g.deleted_at is not null))
            """));

    // A guardian of the player who was unlinked again: a guardian without players.
    private async Task<Guid> UnlinkedGuardianAsync(string document)
    {
        Guid guardian = await LinkAsync(_tenant, _player, document);
        (await Client(_admin).DeleteAsync($"/api/v1/tenants/{_tenant}/players/{_player}/guardians/{guardian}")).EnsureSuccessStatusCode();
        return guardian;
    }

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

    private async Task<Guid> LinkAsync(Guid tenant, Guid player, string document, string documentType = "CC")
    {
        using HttpResponseMessage response = await Client(_admin).PostAsJsonAsync($"/api/v1/tenants/{tenant}/players/{player}/guardians", new JsonObject
        {
            ["firstName"] = "Andrés",
            ["lastName"] = "Pérez",
            ["documentType"] = documentType,
            ["documentNumber"] = document,
            ["phone"] = $"+578{document.PadLeft(9, '0')}",
            ["relationship"] = "FATHER",
            ["receivesNotifications"] = false,
        });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("guardianId").GetGuid();
    }

    // Rows of the academy in the four tables of a person.
    private async Task<string> SnapshotAsync(Guid tenant) =>
        (await _db.ScalarAsync<string>($"""
            select concat_ws('#',
              (select string_agg(to_jsonb(x)::text, '|' order by x.id) from public.people x where x.tenant_id = '{tenant}'),
              (select string_agg(to_jsonb(x)::text, '|' order by x.person_id) from public.players x where x.tenant_id = '{tenant}'),
              (select string_agg(to_jsonb(x)::text, '|' order by x.person_id) from public.guardians x where x.tenant_id = '{tenant}'),
              (select string_agg(to_jsonb(x)::text, '|' order by x.guardian_id, x.player_id) from public.guardian_links x where x.tenant_id = '{tenant}'))
            """))!;

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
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
        using HttpResponseMessage response = await Client(user).PostAsJsonAsync($"/api/v1/tenants/{tenant}/players", new JsonObject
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
