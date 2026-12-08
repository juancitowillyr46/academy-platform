using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AcademyPlatform.Integration.Tests.Tenancy;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-02.14: searching guardians and reading their profile.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class SearchGuardiansTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _owner;

    public SearchGuardiansTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _owner = await CreateMemberAsync(_tenant, "OWNER");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // [Int] Criterion 1: by name, without accents or case, words in any order; how many players each one has and who they are, oldest first; paginated.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    [InlineData("STAFF")]
    [InlineData("VIEWER")]
    public async Task Every_role_searches_guardians_by_name(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        Guid maria = await CreateGuardianAsync(_tenant, "María", "Gómez", "42123456", "+573100000001");
        Guid other = await CreateGuardianAsync(_tenant, "Marta", "Gómez", "43123456", "+573100000002");
        await CreateGuardianAsync(_tenant, "Luis", "Rojas", "44123456", "+573100000003");
        await LinkAsync(_tenant, maria, await CreatePlayerAsync(_tenant, "Juan", "Pérez"), "MOTHER", true);
        await LinkAsync(_tenant, maria, await CreatePlayerAsync(_tenant, "Ana", "Pérez", "2018-02-01"), "MOTHER", true);
        await LinkAsync(_tenant, other, await CreatePlayerAsync(_tenant, "Pedro", "Ruiz"), "MOTHER", true);

        JsonElement page = await PageAsync(user, "search=gomez%20MARIA");
        JsonElement both = await PageAsync(user, "search=g%C3%B3mez&pageSize=1&page=2");

        bool seesPrivateData = role != "VIEWER";
        string type = seesPrivateData ? "\"CC\"" : "null";
        string number = seesPrivateData ? "\"42123456\"" : "null";
        string phone = seesPrivateData ? "\"+573100000001\"" : "null";
        using var expected = JsonDocument.Parse($$$"""
            {"items":[{"id":"{{{maria}}}","fullName":"María Gómez","firstName":"María","lastName":"Gómez","documentType":{{{type}}},"documentNumber":{{{number}}},"phone":{{{phone}}},"playersCount":2,"players":[{"firstName":"Juan","relationship":"MOTHER"},{"firstName":"Ana","relationship":"MOTHER"}]}],
             "page":1,"pageSize":20,"totalCount":1,"totalPages":1}
            """);
        Assert.True(JsonElement.DeepEquals(expected.RootElement, page), page.ToString());
        Assert.Equal((2, 2, "Marta Gómez"), (both.GetProperty("totalCount").GetInt32(), both.GetProperty("totalPages").GetInt32(), both.GetProperty("items")[0].GetProperty("fullName").GetString()));
    }

    // [Int] Criterion 1: staff also find a guardian by the complete document typed in the search; VIEWER does not.
    [Theory]
    [InlineData("STAFF", 1)]
    [InlineData("VIEWER", 0)]
    public async Task The_search_finds_the_complete_document(string role, int found)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        await CreateGuardianAsync(_tenant, "María", "Gómez", "42123456", "+573100000001");

        Assert.Equal(found, (await PageAsync(user, "search=42123456")).GetProperty("totalCount").GetInt32());
    }

    // [Int] Criterion 2: the exact type and number give that guardian or an empty list.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    [InlineData("STAFF")]
    public async Task The_exact_document_finds_the_guardian(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        Guid maria = await CreateGuardianAsync(_tenant, "María", "Gómez", "AB123456", "+573100000001", "PA");
        await CreateGuardianAsync(_tenant, "Marta", "Gómez", "AB123456", "+573100000002", "CE");

        JsonElement found = await PageAsync(user, "documentType=PA&documentNumber=ab123456");
        JsonElement otherType = await PageAsync(user, "documentType=CC&documentNumber=AB123456");
        JsonElement partial = await PageAsync(user, "documentType=PA&documentNumber=AB1234");

        Assert.Equal([maria.ToString()], found.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("id").GetString()));
        Assert.Equal((0, 0), (otherType.GetProperty("totalCount").GetInt32(), partial.GetProperty("totalCount").GetInt32()));
    }

    // [Int] Criterion 2: VIEWER cannot ask whether a document exists; type and number go together.
    [Theory]
    [InlineData("VIEWER", "documentType=CC&documentNumber=42123456", HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE")]
    [InlineData("STAFF", "documentType=CC", HttpStatusCode.BadRequest, "VALIDATION_ERROR")]
    [InlineData("STAFF", "documentNumber=42123456", HttpStatusCode.BadRequest, "VALIDATION_ERROR")]
    [InlineData("STAFF", "documentType=XX&documentNumber=42123456", HttpStatusCode.BadRequest, "VALIDATION_ERROR")]
    [InlineData("STAFF", "search=%00", HttpStatusCode.BadRequest, "VALIDATION_ERROR")]
    public async Task Invalid_or_forbidden_searches(string role, string query, HttpStatusCode status, string code)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        await CreateGuardianAsync(_tenant, "María", "Gómez", "42123456", "+573100000001");

        using HttpResponseMessage response = await GetAsync(user, $"{Url(_tenant)}?{query}");

        await AssertProblemAsync(response, status, code);
    }

    // [Int] Criteria 3 and 5: contact and players in charge, with relationship, primary and notices; VIEWER gets no document, phone or email.
    [Theory]
    [InlineData("OWNER", true)]
    [InlineData("ADMIN", true)]
    [InlineData("STAFF", true)]
    [InlineData("VIEWER", false)]
    public async Task Profile_has_contact_and_players(string role, bool seesPrivateData)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        Guid maria = await CreateGuardianAsync(_tenant, "María", "Gómez", "42123456", "+573100000001", email: "maria@mail.test");
        Guid juan = await CreatePlayerAsync(_tenant, "Juan", "Pérez");
        Guid ana = await CreatePlayerAsync(_tenant, "Ana", "Pérez");
        await LinkAsync(_tenant, maria, juan, "MOTHER", true);
        await LinkAsync(_tenant, maria, ana, "GRANDPARENT", false, receivesNotifications: false);

        using HttpResponseMessage response = await GetAsync(user, $"{Url(_tenant)}/{maria}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        string type = seesPrivateData ? "\"CC\"" : "null";
        string number = seesPrivateData ? "\"42123456\"" : "null";
        string phone = seesPrivateData ? "\"+573100000001\"" : "null";
        string email = seesPrivateData ? "\"maria@mail.test\"" : "null";
        using var expected = JsonDocument.Parse($$$"""
            {"id":"{{{maria}}}","fullName":"María Gómez","firstName":"María","lastName":"Gómez","documentType":{{{type}}},"documentNumber":{{{number}}},"phone":{{{phone}}},"email":{{{email}}},
             "players":[
              {"playerId":"{{{ana}}}","fullName":"Ana Pérez","relationship":"GRANDPARENT","isPrimary":false,"receivesNotifications":false},
              {"playerId":"{{{juan}}}","fullName":"Juan Pérez","relationship":"MOTHER","isPrimary":true,"receivesNotifications":true}]}
            """);
        JsonElement actual = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(JsonElement.DeepEquals(expected.RootElement, actual), actual.ToString());
    }

    // [Int] Criterion 6: a deleted guardian, a person who is not a guardian and one of another academy are not found, nor listed.
    [Fact]
    public async Task Deleted_unknown_and_other_academy_guardians_are_not_found()
    {
        Guid deleted = await CreateGuardianAsync(_tenant, "María", "Borrada", "42123456", "+573100000001");
        await _db.ExecuteAsync($"""
            update public.guardians set deleted_at = now() where person_id = '{deleted}';
            update public.people set deleted_at = now() where id = '{deleted}';
            """);
        Guid player = await CreatePlayerAsync(_tenant, "María", "Jugadora");
        Guid other = await CreateTenantAsync();
        Guid foreign = await CreateGuardianAsync(other, "María", "Ajena", "43123456", "+573100000002");

        Assert.Equal(0, (await PageAsync(_owner, "search=maria")).GetProperty("totalCount").GetInt32());
        Assert.Equal(0, (await PageAsync(_owner, "documentType=CC&documentNumber=43123456")).GetProperty("totalCount").GetInt32());
        foreach (string url in new[] { $"{Url(_tenant)}/{deleted}", $"{Url(_tenant)}/{player}", $"{Url(_tenant)}/{foreign}", $"{Url(other)}/{foreign}", Url(other) })
        {
            using HttpResponseMessage response = await GetAsync(_owner, url);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }

    [Fact]
    public async Task A_session_is_required()
    {
        using HttpClient client = _factory.CreateClient();
        foreach (string url in new[] { Url(_tenant), $"{Url(_tenant)}/{Guid.CreateVersion7()}" })
        {
            using HttpResponseMessage response = await client.GetAsync(url);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }

    private static string Url(Guid tenant) => $"/api/v1/tenants/{tenant}/guardians";

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private async Task<HttpResponseMessage> GetAsync(Guid user, string url)
    {
        using HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return await client.GetAsync(url);
    }

    private async Task<JsonElement> PageAsync(Guid user, string query)
    {
        using HttpResponseMessage response = await GetAsync(user, $"{Url(_tenant)}?{query}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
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
            insert into auth.users (id, email) values ('{user}', '{user:N}@guardians.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }

    private async Task<Guid> CreateGuardianAsync(Guid tenant, string first, string last, string document, string phone, string documentType = "CC", string? email = null)
    {
        var id = Guid.CreateVersion7();
        string emailSql = email is null ? "null" : $"'{email}'";
        await _db.ExecuteAsync($"""
            insert into public.people (id, tenant_id, first_name, last_name, birth_date, document_type, document_number, phone, email) values ('{id}', '{tenant}', '{first}', '{last}', '1985-03-10', '{documentType}', '{document}', '{phone}', {emailSql});
            insert into public.guardians (tenant_id, person_id, notify_channel) values ('{tenant}', '{id}', 'EMAIL');
            """);
        return id;
    }

    private async Task<Guid> CreatePlayerAsync(Guid tenant, string first, string last, string birthDate = "2016-05-14")
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into public.people (id, tenant_id, first_name, last_name, birth_date) values ('{id}', '{tenant}', '{first}', '{last}', '{birthDate}');
            insert into public.players (tenant_id, person_id, status, joined_at) values ('{tenant}', '{id}', 'ACTIVE', '2026-01-01');
            """);
        return id;
    }

    private Task LinkAsync(Guid tenant, Guid guardian, Guid player, string relationship, bool primary, bool receivesNotifications = true) =>
        _db.ExecuteAsync($"insert into public.guardian_links (tenant_id, guardian_id, player_id, relationship, is_primary, receives_notifications) values ('{tenant}', '{guardian}', '{player}', '{relationship}', {(primary ? "true" : "false")}, {(receivesNotifications ? "true" : "false")})");
}
