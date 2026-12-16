using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-02.05: positions and dominant foot of a player, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class PlayerPositionsTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _admin;
    private Guid _player;

    public PlayerPositionsTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _admin = await CreateMemberAsync(_tenant, "ADMIN");
        _player = await CreatePlayerAsync(_admin, _tenant, "1088123456");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // [Int] Criterion 1: one primary and the others secondary, replacing the previous ones; null and an empty list remove them all.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    public async Task Saves_replaces_and_removes_the_positions(string role)
    {
        Guid user = role == "ADMIN" ? _admin : await CreateMemberAsync(_tenant, role);

        await ChangeOkAsync(user, Positions("MIDFIELDER", "FORWARD", "DEFENDER"));
        Assert.Equal("DEFENDER:false,FORWARD:false,MIDFIELDER:true", await PositionsAsync(_player));
        Assert.Equal(3, await CountAsync($"player_positions where player_id = '{_player}' and created_by = '{user}'"));

        await ChangeOkAsync(user, Positions("GOALKEEPER"));
        Assert.Equal("GOALKEEPER:true", await PositionsAsync(_player));

        await ChangeOkAsync(user, Positions(null));
        Assert.Equal("", await PositionsAsync(_player));
        Assert.Equal(4, await CountAsync($"audit_logs where tenant_id = '{_tenant}' and entity = 'player_positions' and action = 'DELETE' and user_id = '{user}'"));
    }

    // [Int] Criterion 2: repeated, the primary also among the others, others without a primary, only one of the two, or a value out of the list.
    [Theory]
    [InlineData("repeated", """{"primaryPosition":"DEFENDER","otherPositions":["FORWARD","FORWARD"]}""", "otherPositions")]
    [InlineData("primary among others", """{"primaryPosition":"DEFENDER","otherPositions":["DEFENDER"]}""", "otherPositions")]
    [InlineData("others without primary", """{"primaryPosition":null,"otherPositions":["FORWARD"]}""", "primaryPosition")]
    [InlineData("primary alone", """{"primaryPosition":"DEFENDER"}""", "otherPositions")]
    [InlineData("out of the list", """{"primaryPosition":"LIBERO","otherPositions":[]}""", null)]
    public async Task Invalid_positions_change_nothing(string reason, string json, string? field)
    {
        await ChangeOkAsync(_admin, Positions("GOALKEEPER", "DEFENDER"));
        string before = await PositionsAsync(_player);

        using HttpResponseMessage response = await ChangeAsync(_admin, _tenant, _player, JsonNode.Parse(json)!.AsObject());

        await AssertValidationAsync(response, field);
        Assert.True(before == await PositionsAsync(_player), reason);
    }

    // [Int] Criterion 3: the dominant foot is saved; what is not sent does not change; another value is rejected.
    [Fact]
    public async Task The_dominant_foot_is_saved_and_kept()
    {
        await ChangeOkAsync(_admin, new JsonObject { ["dominantFoot"] = "LEFT" });
        await ChangeOkAsync(_admin, new JsonObject { ["status"] = "INACTIVE" });
        await ChangeOkAsync(_admin, Positions("FORWARD"));
        Assert.Equal("LEFT", await _db.ScalarAsync<string>($"select dominant_foot from public.players where person_id = '{_player}'"));

        using HttpResponseMessage response = await ChangeAsync(_admin, _tenant, _player, new JsonObject { ["dominantFoot"] = "SIDE" });

        await AssertValidationAsync(response, null);
        Assert.Equal("LEFT", await _db.ScalarAsync<string>($"select dominant_foot from public.players where person_id = '{_player}'"));
    }

    // [Int] Criterion 4: the file brings the foot, the primary and the others in the order of the list, for every role.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("VIEWER")]
    public async Task The_file_has_the_positions_and_the_foot(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        await ChangeOkAsync(_admin, Positions("DEFENDER", "FORWARD", "GOALKEEPER", "MIDFIELDER"));
        await ChangeOkAsync(_admin, new JsonObject { ["dominantFoot"] = "BOTH" });
        Guid empty = await CreatePlayerAsync(_admin, _tenant, "1088123457");

        JsonElement file = await FileAsync(user, _player);
        JsonElement none = await FileAsync(user, empty);

        Assert.Equal("BOTH", file.GetProperty("dominantFoot").GetString());
        Assert.Equal("DEFENDER", file.GetProperty("primaryPosition").GetString());
        Assert.Equal(["GOALKEEPER", "MIDFIELDER", "FORWARD"], file.GetProperty("otherPositions").EnumerateArray().Select(p => p.GetString()));
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, 0), (none.GetProperty("dominantFoot").ValueKind, none.GetProperty("primaryPosition").ValueKind, none.GetProperty("otherPositions").GetArrayLength()));
    }

    // [Int] Criterion 5: STAFF and VIEWER cannot change them, through the API or the database; nothing changes.
    // STAFF may insert rows since HU-02.23 (positions at registration), but not change or delete them.
    [Theory]
    [InlineData("STAFF")]
    [InlineData("VIEWER")]
    public async Task Other_roles_cannot_change_them(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        await ChangeOkAsync(_admin, Positions("GOALKEEPER", "DEFENDER"));
        string before = await PositionsAsync(_player);

        foreach (JsonObject body in (JsonObject[])[Positions("FORWARD"), new JsonObject { ["dominantFoot"] = "RIGHT" }])
        {
            using HttpResponseMessage response = await ChangeAsync(user, _tenant, _player, body);
            await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        }

        Assert.Equal(0, await SqlAsync(user, _tenant, Delete(_tenant)));
        Assert.Equal(0, await SqlAsync(user, _tenant, $"with u as (update public.player_positions set is_primary = false where player_id = '{_player}' returning 1) select count(*) from u"));
        if (role == "VIEWER")
        {
            Assert.Equal("42501", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(user, _tenant, Insert(_tenant, _player, "FORWARD")))).SqlState);
        }

        Assert.Equal(before, await PositionsAsync(_player));
        Assert.Null(await _db.ScalarAsync<string>($"select dominant_foot from public.players where person_id = '{_player}'"));
    }

    // [Int] Criteria 5 and 6: A cannot read or write B's positions, through the API (404) or the database (RLS of player_positions).
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        Guid playerB = await CreatePlayerAsync(adminB, tenantB, "1088123456");
        using (HttpResponseMessage saved = await ChangeAsync(adminB, tenantB, playerB, Positions("FORWARD", "DEFENDER")))
        {
            saved.EnsureSuccessStatusCode();
        }

        foreach (Guid tenant in (Guid[])[_tenant, tenantB])
        {
            using HttpResponseMessage change = await ChangeAsync(_admin, tenant, playerB, Positions("GOALKEEPER"));
            await AssertProblemAsync(change, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
            using HttpResponseMessage file = await GetAsync(_admin, $"{Url(tenant, playerB)}");
            await AssertProblemAsync(file, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        foreach (Guid tenant in (Guid[])[_tenant, tenantB])
        {
            Assert.Equal(0, await SqlAsync(_admin, tenant, $"select count(*) from public.player_positions where tenant_id = '{tenantB}'"));
            Assert.Equal(0, await SqlAsync(_admin, tenant, Delete(tenantB)));
            Assert.Equal(0, await SqlAsync(_admin, tenant, $"with u as (update public.player_positions set is_primary = false where tenant_id = '{tenantB}' returning 1) select count(*) from u"));
            await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_admin, tenant, Insert(tenantB, playerB, "GOALKEEPER")));
        }

        Assert.Equal("DEFENDER:false,FORWARD:true", await PositionsAsync(playerB));
        Assert.Equal(1, await SqlAsync(_admin, _tenant, Insert(_tenant, _player, "GOALKEEPER")));
    }

    [Fact]
    public async Task A_session_is_required()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage response = await client.PatchAsJsonAsync(Url(_tenant, _player), Positions("FORWARD"));
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static string Url(Guid tenant, Guid player) => $"/api/v1/tenants/{tenant}/players/{player}";

    private static JsonObject Positions(string? primary, params string[] others) =>
        new() { ["primaryPosition"] = primary, ["otherPositions"] = new JsonArray([.. others.Select(o => JsonValue.Create(o))]) };

    private static string Insert(Guid tenant, Guid player, string position) =>
        $"with i as (insert into public.player_positions (tenant_id, player_id, position, is_primary) values ('{tenant}', '{player}', '{position}', false) returning 1) select count(*) from i";

    private static string Delete(Guid tenant) =>
        $"with d as (delete from public.player_positions where tenant_id = '{tenant}' returning 1) select count(*) from d";

    private async Task ChangeOkAsync(Guid user, JsonObject body)
    {
        using HttpResponseMessage response = await ChangeAsync(user, _tenant, _player, body);
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
    }

    private async Task<HttpResponseMessage> ChangeAsync(Guid user, Guid tenant, Guid player, JsonObject body)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return await client.PatchAsJsonAsync(Url(tenant, player), body);
    }

    private async Task<HttpResponseMessage> GetAsync(Guid user, string url)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return await client.GetAsync(url);
    }

    private async Task<JsonElement> FileAsync(Guid user, Guid player)
    {
        using HttpResponseMessage response = await GetAsync(user, Url(_tenant, player));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private async Task<string> PositionsAsync(Guid player) =>
        await _db.ScalarAsync<string>($"select coalesce(string_agg(position || ':' || is_primary, ',' order by position), '') from public.player_positions where player_id = '{player}'") ?? "";

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private static async Task AssertValidationAsync(HttpResponseMessage response, string? field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
        if (field is not null)
        {
            Assert.Contains(field, body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
        }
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
            insert into auth.users (id, email) values ('{user}', '{user:N}@positions.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }

    private async Task<Guid> CreatePlayerAsync(Guid user, Guid tenant, string document)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        using HttpResponseMessage response = await client.PostAsJsonAsync($"/api/v1/tenants/{tenant}/players", new JsonObject
        {
            ["player"] = new JsonObject { ["firstName"] = "Juan", ["lastName"] = "Pérez", ["documentType"] = "TI", ["documentNumber"] = document, ["birthDate"] = "2016-05-14" },
            ["guardian"] = new JsonObject { ["firstName"] = "María", ["lastName"] = "Gómez", ["documentType"] = "CC", ["documentNumber"] = $"4{document}", ["phone"] = $"+574{document.PadLeft(9, '0')}" },
            ["relationship"] = "MOTHER",
        });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("playerId").GetGuid();
    }

    private Task<long> SqlAsync(Guid user, Guid tenant, string sql) =>
        _db.ScalarAsync<long>($"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{tenant}'; {sql}", _db.AppApiConnectionString);

    private Task<long> CountAsync(string from) => _db.ScalarAsync<long>($"select count(*) from public.{from}");
}
