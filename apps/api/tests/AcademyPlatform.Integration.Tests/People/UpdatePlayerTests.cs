using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-02.12 and HU-02.19: changing the status and the join date of a player, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class UpdatePlayerTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _admin;
    private Guid _player;
    private Guid _guardian;

    public UpdatePlayerTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _admin = await CreateMemberAsync(_tenant, "ADMIN");
        (_player, _guardian) = await CreatePlayerAsync(_admin, _tenant, "1088123456", "42123456");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // Criterion 1.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    public async Task Changes_the_status(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);

        foreach (string status in (string[])["INACTIVE", "GRADUATED", "ACTIVE"])
        {
            using HttpResponseMessage response = await ChangeAsync(user, _tenant, _player, Status(status));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal(["id", "status"], body.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
            Assert.Equal((_player, status), (body.GetProperty("id").GetGuid(), body.GetProperty("status").GetString()));
            Assert.Equal(1, await CountAsync($"players where person_id = '{_player}' and status = '{status}' and updated_by = '{user}'"));
        }
    }

    // Criterion 2.
    [Fact]
    public async Task The_same_status_changes_nothing()
    {
        string before = await RowAsync(_tenant);
        long logs = await LogsAsync();

        using HttpResponseMessage response = await ChangeAsync(_admin, _tenant, _player, Status("ACTIVE"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(before, await RowAsync(_tenant));
        Assert.Equal(logs, await LogsAsync());
    }

    // Criterion 3.
    [Theory]
    [InlineData("STAFF")]
    [InlineData("VIEWER")]
    public async Task Other_roles_cannot_change_it(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        string before = await RowAsync(_tenant);

        using HttpResponseMessage response = await ChangeAsync(user, _tenant, _player, Status("INACTIVE"));

        await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        Assert.Equal(0, await SqlAsync(user, _tenant, Update(_tenant)));
        Assert.Equal(before, await RowAsync(_tenant));
        Assert.Equal(1, await SqlAsync(_admin, _tenant, Update(_tenant)));
    }

    // Criterion 4: A cannot read or write B.
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        (Guid playerB, _) = await CreatePlayerAsync(adminB, tenantB, "1088123456", "42123456");
        string before = await RowAsync(tenantB);

        // HU-02.19 criterion 5: the join date is isolated too.
        foreach (Guid tenant in (Guid[])[_tenant, tenantB])
        {
            foreach (JsonObject body in (JsonObject[])[Status("INACTIVE"), JoinedAt("2024-02-01")])
            {
                using HttpResponseMessage response = await ChangeAsync(_admin, tenant, playerB, body);
                await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
            }
        }

        Assert.Equal(0, await SqlAsync(_admin, tenantB, Update(tenantB)));
        Assert.Equal(0, await SqlAsync(_admin, _tenant, Update(tenantB)));
        Assert.Equal(before, await RowAsync(tenantB));
    }

    // Criterion 5.
    [Fact]
    public async Task Only_players_are_found()
    {
        foreach (Guid person in (Guid[])[Guid.CreateVersion7(), _guardian])
        {
            using HttpResponseMessage response = await ChangeAsync(_admin, _tenant, person, Status("INACTIVE"));
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }
    }

    // Criterion 6.
    [Theory]
    [InlineData("{}", true)]
    [InlineData("""{"status":null}""", true)]
    [InlineData("""{"status":"RETIRED"}""", false)]
    public async Task Invalid_status(string json, bool namesTheField)
    {
        string before = await RowAsync(_tenant);

        using HttpResponseMessage response = await ChangeAsync(_admin, _tenant, _player, JsonNode.Parse(json)!.AsObject());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
        if (namesTheField)
        {
            Assert.Contains("status", body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
        }

        Assert.Equal(before, await RowAsync(_tenant));
    }

    // Criterion 7.
    [Fact]
    public async Task A_failure_changes_nothing()
    {
        string before = await RowAsync(_tenant);
        long logs = await LogsAsync();
        string name = $"test_fail_{_tenant:N}";
        await _db.ExecuteAsync($"""
            create function public.{name}() returns trigger language plpgsql as $$ begin if new.tenant_id = '{_tenant}' then raise exception 'test'; end if; return new; end $$;
            create trigger {name} before update on public.players for each row execute function public.{name}();
            """);
        try
        {
            using HttpResponseMessage response = await ChangeAsync(_admin, _tenant, _player, Status("INACTIVE"));

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.Equal(before, await RowAsync(_tenant));
            Assert.Equal(logs, await LogsAsync());
        }
        finally
        {
            await _db.ExecuteAsync($"drop trigger {name} on public.players; drop function public.{name}()");
        }
    }

    // Criterion 8.
    [Fact]
    public async Task The_audit_log_keeps_the_change()
    {
        (await ChangeAsync(_admin, _tenant, _player, Status("GRADUATED"))).EnsureSuccessStatusCode();

        Assert.Equal(1, await CountAsync($$"""
            audit_logs where tenant_id = '{{_tenant}}' and action = 'UPDATE' and entity = 'players' and entity_id = '{{_player}}' and user_id = '{{_admin}}'
              and created_at is not null and changes = '{"before": {"status": "ACTIVE"}, "after": {"status": "GRADUATED"} }'::jsonb
            """));
    }

    // [Int] HU-02.19 criterion 5: the join date alone; never in the future or before the birth date (2016-05-14).
    [Fact]
    public async Task Corrects_the_date_the_player_joined()
    {
        using (HttpResponseMessage response = await ChangeAsync(_admin, _tenant, _player, JoinedAt("2023-03-01")))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        Assert.Equal(1, await CountAsync($"players where person_id = '{_player}' and joined_at = '2023-03-01' and status = 'ACTIVE' and updated_by = '{_admin}'"));
        string before = await RowAsync(_tenant);
        string future = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

        foreach (string date in (string[])[future, "2016-05-13"])
        {
            using HttpResponseMessage response = await ChangeAsync(_admin, _tenant, _player, JoinedAt(date));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
            Assert.Equal(["joinedAt"], body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
            Assert.Equal(before, await RowAsync(_tenant));
        }
    }

    // Contract: 401.
    [Fact]
    public async Task A_session_is_required()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage response = await client.PatchAsJsonAsync(Url(_tenant, _player), Status("INACTIVE"));

        await AssertProblemAsync(response, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
    }

    private static string Url(Guid tenant, Guid player) => $"/api/v1/tenants/{tenant}/players/{player}";

    private static JsonObject Status(string status) => new() { ["status"] = status };

    private static JsonObject JoinedAt(string date) => new() { ["joinedAt"] = date };

    private static string Update(Guid tenant) =>
        $"with u as (update public.players set status = 'INACTIVE' where tenant_id = '{tenant}' returning 1) select count(*) from u";

    private async Task<HttpResponseMessage> ChangeAsync(Guid user, Guid tenant, Guid player, JsonObject body)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return await client.PatchAsJsonAsync(Url(tenant, player), body);
    }

    private async Task<string> RowAsync(Guid tenant) =>
        (await _db.ScalarAsync<string>($"select string_agg(to_jsonb(p)::text, '|' order by person_id) from public.players p where tenant_id = '{tenant}'"))!;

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
