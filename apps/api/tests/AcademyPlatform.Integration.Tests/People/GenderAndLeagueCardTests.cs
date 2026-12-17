using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-02.20: gender of a person and league card of a player, saved through the API and shown in the player file.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class GenderAndLeagueCardTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _admin;
    private Guid _player;

    public GenderAndLeagueCardTests(DatabaseFixture db)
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

    // [Int] Criterion 1: the gender is saved, does not change when it is not sent, and a value out of the list is a 400 (without the field, like every closed list); the audit log hides it.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    public async Task Saves_the_gender(string role)
    {
        Guid user = role == "ADMIN" ? _admin : await CreateMemberAsync(_tenant, role);

        await PatchOkAsync(user, PersonUrl(_tenant, _player), new() { ["gender"] = "FEMALE" });
        Assert.Equal("FEMALE", await GenderAsync(_player));

        await PatchOkAsync(user, PersonUrl(_tenant, _player), new() { ["lastName"] = "Gómez" });
        Assert.Equal("FEMALE", await GenderAsync(_player));

        using HttpResponseMessage invalid = await PatchAsync(user, PersonUrl(_tenant, _player), new() { ["gender"] = "OTHER" });
        await AssertValidationAsync(invalid, null);
        Assert.Equal("FEMALE", await GenderAsync(_player));

        string text = (await _db.ScalarAsync<string>($"select string_agg(changes::text, ' ') from public.audit_logs where tenant_id = '{_tenant}' and entity = 'people'"))!;
        Assert.DoesNotContain("FEMALE", text, StringComparison.Ordinal);
    }

    // [Int] Criterion 2: the league card is saved in capitals, may repeat between players, and a badly written one is a 400.
    [Fact]
    public async Task Saves_the_league_card()
    {
        Guid owner = await CreateMemberAsync(_tenant, "OWNER");
        Guid other = await CreatePlayerAsync(_admin, _tenant, "1088654321");

        foreach (Guid player in (Guid[])[_player, other])
        {
            await PatchOkAsync(owner, PlayerUrl(_tenant, player), new() { ["leagueCardNumber"] = "ab123" });
            Assert.Equal("AB123", await CardAsync(player));
        }

        foreach (string card in (string[])["AB 12", new string('A', 21), ""])
        {
            using HttpResponseMessage invalid = await PatchAsync(owner, PlayerUrl(_tenant, _player), new() { ["leagueCardNumber"] = card });
            await AssertValidationAsync(invalid, "leagueCardNumber");
        }

        Assert.Equal("AB123", await CardAsync(_player));
    }

    // [Int] Criterion 3: the file brings both to STAFF and hides them (null) from VIEWER.
    [Fact]
    public async Task The_file_shows_them_except_to_viewers()
    {
        await PatchOkAsync(_admin, PersonUrl(_tenant, _player), new() { ["gender"] = "FEMALE" });
        await PatchOkAsync(_admin, PlayerUrl(_tenant, _player), new() { ["leagueCardNumber"] = "AB123" });

        JsonElement staff = await FileAsync(await CreateMemberAsync(_tenant, "STAFF"));
        Assert.Equal("FEMALE", staff.GetProperty("gender").GetString());
        Assert.Equal("AB123", staff.GetProperty("leagueCardNumber").GetString());

        JsonElement viewer = await FileAsync(await CreateMemberAsync(_tenant, "VIEWER"));
        Assert.Equal(JsonValueKind.Null, viewer.GetProperty("gender").ValueKind);
        Assert.Equal(JsonValueKind.Null, viewer.GetProperty("leagueCardNumber").ValueKind);
    }

    // [Int] Criterion 4: A cannot change B's gender or league card, through A's route or B's; B does not change.
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        Guid playerB = await CreatePlayerAsync(adminB, tenantB, "1088123456");

        foreach (Guid tenant in (Guid[])[_tenant, tenantB])
        {
            using HttpResponseMessage gender = await PatchAsync(_admin, PersonUrl(tenant, playerB), new() { ["gender"] = "MALE" });
            await AssertProblemAsync(gender, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
            using HttpResponseMessage card = await PatchAsync(_admin, PlayerUrl(tenant, playerB), new() { ["leagueCardNumber"] = "XYZ9" });
            await AssertProblemAsync(card, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        Assert.Null(await GenderAsync(playerB));
        Assert.Null(await CardAsync(playerB));
    }

    private static string PersonUrl(Guid tenant, Guid person) => $"/api/v1/tenants/{tenant}/people/{person}";

    private static string PlayerUrl(Guid tenant, Guid player) => $"/api/v1/tenants/{tenant}/players/{player}";

    private async Task PatchOkAsync(Guid user, string url, JsonObject body)
    {
        using HttpResponseMessage response = await PatchAsync(user, url, body);
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
    }

    private async Task<HttpResponseMessage> PatchAsync(Guid user, string url, JsonObject body)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return await client.PatchAsJsonAsync(url, body);
    }

    private async Task<JsonElement> FileAsync(Guid user)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        using HttpResponseMessage response = await client.GetAsync(PlayerUrl(_tenant, _player));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private Task<string?> GenderAsync(Guid person) =>
        _db.ScalarAsync<string?>($"select gender from public.people where id = '{person}'");

    private Task<string?> CardAsync(Guid player) =>
        _db.ScalarAsync<string?>($"select league_card_number from public.players where person_id = '{player}'");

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
            insert into auth.users (id, email) values ('{user}', '{user:N}@gender.test');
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
            ["player"] = new JsonObject { ["firstName"] = "Ana", ["lastName"] = "Pérez", ["documentType"] = "TI", ["documentNumber"] = document, ["birthDate"] = "2016-05-14" },
            ["guardian"] = new JsonObject { ["firstName"] = "María", ["lastName"] = "Gómez", ["documentType"] = "CC", ["documentNumber"] = $"4{document}", ["phone"] = $"+574{document.PadLeft(9, '0')}" },
            ["relationship"] = "MOTHER",
        });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("playerId").GetGuid();
    }
}
