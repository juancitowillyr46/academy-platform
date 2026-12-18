using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AcademyPlatform.Integration.Tests.Tenancy;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-02.08: searching players and reading their profile.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class SearchPlayersTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _owner;

    public SearchPlayersTests(DatabaseFixture db)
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

    // Criterion 1.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    [InlineData("STAFF")]
    [InlineData("VIEWER")]
    public async Task Every_role_searches_by_part_of_the_name(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        Guid player = await CreatePlayerAsync(_tenant, "José", "Núñez");
        await CreatePlayerAsync(_tenant, "Luis", "Rojas");
        await LinkAsync(_tenant, await CreatePersonAsync(_tenant, "María", "Gómez"), player, "MOTHER", true);

        foreach (string search in new[] { "nunez", "NÚÑ", "jose", "Nún" })
        {
            JsonElement page = await PageAsync(user, $"search={Uri.EscapeDataString(search)}");
            JsonElement item = Assert.Single(page.GetProperty("items").EnumerateArray());
            Assert.Equal(["id", "fullName", "firstName", "lastName", "birthDate", "age", "status", "primaryGuardianName", "hasActiveConsent"], item.EnumerateObject().Select(p => p.Name));
            Assert.Equal(player, item.GetProperty("id").GetGuid());
            Assert.Equal("José Núñez", item.GetProperty("fullName").GetString());
            Assert.Equal("2016-05-14", item.GetProperty("birthDate").GetString());
            Assert.Equal("ACTIVE", item.GetProperty("status").GetString());
            Assert.Equal("María Gómez", item.GetProperty("primaryGuardianName").GetString());
            Assert.Equal(1, page.GetProperty("totalCount").GetInt32());
        }
    }

    // Criterion 1.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    [InlineData("STAFF")]
    public async Task Staff_search_by_the_complete_document(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        await CreatePlayerAsync(_tenant, "Ana", "Ruiz", document: "AB123456");

        Assert.Equal(["Ana Ruiz"], await NamesAsync(user, "search=ab123456"));
        Assert.Empty(await NamesAsync(user, "search=AB12345"));
    }

    // Criterion 2.
    [Theory]
    [InlineData("", "A,G,I")]
    [InlineData("status=", "A,G,I")]
    [InlineData("status=INACTIVE", "I")]
    [InlineData("status=ACTIVE,GRADUATED", "A,G")]
    public async Task Filters_by_status(string query, string expected)
    {
        ArgumentNullException.ThrowIfNull(expected);
        await CreatePlayerAsync(_tenant, "N", "A");
        await CreatePlayerAsync(_tenant, "N", "I", status: "INACTIVE");
        await CreatePlayerAsync(_tenant, "N", "G", status: "GRADUATED");

        Assert.Equal(expected.Split(',').Select(n => $"N {n}"), await NamesAsync(_owner, query));
    }

    // Criteria 3 and 4.
    // HU-02.16 criterion 5: the profile also has the first and last names, for every role.
    // HU-02.19 criterion 4: and the date the player joined, for every role.
    // HU-02.13 criterion 2: and the player's phone and email, null for VIEWER.
    // [Int] HU-02.14 criterion 4: and whether each guardian receives the notices.
    // [Int] HU-05.02 criterion 3: and the balance, null for VIEWER.
    [Theory]
    [InlineData("OWNER", true)]
    [InlineData("ADMIN", true)]
    [InlineData("STAFF", true)]
    [InlineData("VIEWER", false)]
    public async Task Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(string role, bool seesPrivateData)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        Guid player = await CreatePlayerAsync(_tenant, "Juan", "Pérez", document: "1088");
        await _db.ExecuteAsync($"update public.people set phone = '+573100000009', email = 'juan@mail.test' where id = '{player}'");
        Guid secondary = await CreatePersonAsync(_tenant, "Andrés", "Abad", phone: "+573100000002");
        Guid primary = await CreatePersonAsync(_tenant, "María", "Zapata", phone: "+573100000001");
        await LinkAsync(_tenant, secondary, player, "FATHER", false);
        await LinkAsync(_tenant, primary, player, "MOTHER", true);
        await _db.ExecuteAsync($"update public.guardian_links set receives_notifications = false where guardian_id = '{secondary}'");

        using HttpResponseMessage response = await GetAsync(user, $"{Url(_tenant)}/{player}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        int age = await AgeAsync(_tenant, "2016-05-14");
        string phone = seesPrivateData ? "\"+573100000001\"" : "null";
        string other = seesPrivateData ? "\"+573100000002\"" : "null";
        string type = seesPrivateData ? "\"TI\"" : "null";
        string number = seesPrivateData ? "\"1088\"" : "null";
        string playerPhone = seesPrivateData ? "\"+573100000009\"" : "null";
        string email = seesPrivateData ? "\"juan@mail.test\"" : "null";
        string consent = seesPrivateData ? "false" : "null";
        string balance = seesPrivateData ? """{"pending":0,"pendingCount":0,"overdue":0,"overdueCount":0}""" : "null";
        using var expected = JsonDocument.Parse($$$"""
            {"id":"{{{player}}}","fullName":"Juan Pérez","firstName":"Juan","lastName":"Pérez","birthDate":"2016-05-14","age":{{{age}}},"documentType":{{{type}}},"documentNumber":{{{number}}},"phone":{{{playerPhone}}},"email":{{{email}}},"gender":null,"status":"ACTIVE","joinedAt":"2026-01-01","leagueCardNumber":null,"dominantFoot":null,"primaryPosition":null,"otherPositions":[],"hasActiveConsent":{{{consent}}},
             "guardians":[
              {"id":"{{{primary}}}","fullName":"María Zapata","phone":{{{phone}}},"relationship":"MOTHER","isPrimary":true,"receivesNotifications":true},
              {"id":"{{{secondary}}}","fullName":"Andrés Abad","phone":{{{other}}},"relationship":"FATHER","isPrimary":false,"receivesNotifications":false}],
             "balance":{{{balance}}}}
            """);
        JsonElement actual = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(JsonElement.DeepEquals(expected.RootElement, actual), actual.ToString());
    }

    // HU-02.15 criterion 7: age in the academy's time zone, active GENERAL consent and the filter of players without it.
    [Fact]
    public async Task Search_has_age_and_consent_and_filters_players_without_consent()
    {
        // An academy far from UTC: its today often differs from the server's.
        await _db.ExecuteAsync($"update public.tenants set timezone = 'Pacific/Kiritimati' where id = '{_tenant}'");
        Guid staff = await CreateMemberAsync(_tenant, "STAFF");
        Guid viewer = await CreateMemberAsync(_tenant, "VIEWER");
        Guid grantor = await CreatePersonAsync(_tenant, "Laura", "Ríos");
        Guid consented = await CreatePlayerAsync(_tenant, "Ana", "Consent");
        Guid revoked = await CreatePlayerAsync(_tenant, "Bea", "Consent");
        Guid healthOnly = await CreatePlayerAsync(_tenant, "Carla", "Consent");
        Guid none = await CreatePlayerAsync(_tenant, "Dora", "Consent");
        await CreatePlayerAsync(_tenant, "Eva", "Consent", status: "INACTIVE");
        await ConsentAsync(_tenant, consented, grantor, "GENERAL", revokedAt: null);
        await ConsentAsync(_tenant, revoked, grantor, "GENERAL", revokedAt: "now()");
        await ConsentAsync(_tenant, healthOnly, grantor, "HEALTH", revokedAt: null);

        // Another academy: a person with the same name and an active GENERAL consent does not count.
        Guid other = await CreateTenantAsync();
        Guid otherPlayer = await CreatePlayerAsync(other, "Dora", "Consent");
        await ConsentAsync(other, otherPlayer, await CreatePersonAsync(other, "Otra", "Madre"), "GENERAL", revokedAt: null);

        // Birthday today in the academy (turns 10) and tomorrow (still 9).
        await _db.ExecuteAsync($"""
            update public.people set birth_date = (now() at time zone 'Pacific/Kiritimati')::date - interval '10 years' where id = '{consented}';
            update public.people set birth_date = (now() at time zone 'Pacific/Kiritimati')::date + interval '1 day' - interval '10 years' where id = '{revoked}';
            update public.people set birth_date = null where id = '{none}';
            """);

        JsonElement all = await PageAsync(staff, "search=consent&status=ACTIVE");
        var items = all.GetProperty("items").EnumerateArray().ToDictionary(i => i.GetProperty("id").GetGuid());
        Assert.Equal(4, items.Count);
        Assert.True(items[consented].GetProperty("hasActiveConsent").GetBoolean());
        Assert.False(items[revoked].GetProperty("hasActiveConsent").GetBoolean());
        Assert.False(items[healthOnly].GetProperty("hasActiveConsent").GetBoolean());
        Assert.False(items[none].GetProperty("hasActiveConsent").GetBoolean());
        Assert.Equal(10, items[consented].GetProperty("age").GetInt32());
        Assert.Equal(9, items[revoked].GetProperty("age").GetInt32());
        Assert.Equal(await AgeAsync(_tenant, "2016-05-14"), items[healthOnly].GetProperty("age").GetInt32());
        Assert.Equal(JsonValueKind.Null, items[none].GetProperty("age").ValueKind);

        JsonElement without = await PageAsync(staff, "status=ACTIVE&withoutConsent=true");
        Assert.Equal(3, without.GetProperty("totalCount").GetInt32());
        Assert.Equal(
            new[] { revoked, healthOnly, none }.Order(),
            without.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("id").GetGuid()).Order());

        using HttpResponseMessage profile = await GetAsync(staff, $"{Url(_tenant)}/{consented}");
        Assert.Equal(10, (await profile.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("age").GetInt32());

        // VIEWER cannot read consents (RLS): no value and no filter.
        JsonElement seenByViewer = await PageAsync(viewer, "search=consent&status=ACTIVE");
        Assert.All(seenByViewer.GetProperty("items").EnumerateArray(), i => Assert.Equal(JsonValueKind.Null, i.GetProperty("hasActiveConsent").ValueKind));
        using HttpResponseMessage filtered = await GetAsync(viewer, $"{Url(_tenant)}?withoutConsent=true");
        await AssertProblemAsync(filtered, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
    }

    // [Int] HU-02.21 criterion 1: the file says whether there is an unrevoked GENERAL consent; null for VIEWER; another academy's consent does not count.
    [Fact]
    public async Task Profile_has_the_active_consent()
    {
        Guid staff = await CreateMemberAsync(_tenant, "STAFF");
        Guid admin = await CreateMemberAsync(_tenant, "ADMIN");
        Guid viewer = await CreateMemberAsync(_tenant, "VIEWER");
        Guid grantor = await CreatePersonAsync(_tenant, "Laura", "Ríos");
        Guid consented = await CreatePlayerAsync(_tenant, "Ana", "Consent");
        Guid revoked = await CreatePlayerAsync(_tenant, "Bea", "Consent");
        Guid healthOnly = await CreatePlayerAsync(_tenant, "Carla", "Consent");
        Guid sameDocument = await CreatePlayerAsync(_tenant, "Dora", "Consent", document: "DOC777");
        await ConsentAsync(_tenant, consented, grantor, "GENERAL", revokedAt: null);
        await ConsentAsync(_tenant, revoked, grantor, "GENERAL", revokedAt: "now()");
        await ConsentAsync(_tenant, healthOnly, grantor, "HEALTH", revokedAt: null);

        Guid other = await CreateTenantAsync();
        Guid otherPlayer = await CreatePlayerAsync(other, "Dora", "Consent", document: "DOC777");
        await ConsentAsync(other, otherPlayer, await CreatePersonAsync(other, "Otra", "Madre"), "GENERAL", revokedAt: null);

        Assert.True((await ProfileAsync(staff, consented)).GetProperty("hasActiveConsent").GetBoolean());
        Assert.False((await ProfileAsync(staff, revoked)).GetProperty("hasActiveConsent").GetBoolean());
        Assert.False((await ProfileAsync(staff, healthOnly)).GetProperty("hasActiveConsent").GetBoolean());
        Assert.False((await ProfileAsync(admin, sameDocument)).GetProperty("hasActiveConsent").GetBoolean());
        Assert.Equal(JsonValueKind.Null, (await ProfileAsync(viewer, consented)).GetProperty("hasActiveConsent").ValueKind);
    }

    // Criterion 4.
    [Fact]
    public async Task Viewers_do_not_find_players_by_document()
    {
        Guid viewer = await CreateMemberAsync(_tenant, "VIEWER");
        await CreatePlayerAsync(_tenant, "Ana", "Ruiz", document: "AB123456");

        Assert.Empty(await NamesAsync(viewer, "search=AB123456"));
    }

    // Criterion 5.
    [Fact]
    public async Task Players_of_another_academy_are_not_visible()
    {
        Guid other = await CreateTenantAsync();
        Guid player = await CreatePlayerAsync(other, "Ajeno", "Ruiz", document: "777");

        Assert.Empty(await NamesAsync(_owner, "search=ajeno"));
        Assert.Empty(await NamesAsync(_owner, "search=777"));
        Assert.Empty(await NamesAsync(_owner, ""));
        foreach (string url in new[] { $"{Url(_tenant)}/{player}", $"{Url(other)}/{player}", Url(other) })
        {
            using HttpResponseMessage response = await GetAsync(_owner, url);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }

    // Criterion 6.
    [Fact]
    public async Task Unknown_player_is_not_found()
    {
        using HttpResponseMessage response = await GetAsync(_owner, $"{Url(_tenant)}/{Guid.CreateVersion7()}");

        await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
    }

    // Criterion 7.
    [Theory]
    [InlineData("%", "N Uno%")]
    [InlineData("_", "N Dos_")]
    [InlineData("\\", "N Tres\\")]
    public async Task Wildcards_are_literal(string search, string expected)
    {
        foreach (string name in new[] { "Uno%", "Dos_", "Tres\\", "Cuatro" })
        {
            await CreatePlayerAsync(_tenant, "N", name);
        }

        Assert.Equal([expected], await NamesAsync(_owner, $"search={Uri.EscapeDataString(search)}"));
    }

    // Criterion 8.
    [Fact]
    public async Task Words_are_found_in_any_order()
    {
        await CreatePlayerAsync(_tenant, "Juan", "Pérez");
        await CreatePlayerAsync(_tenant, "Juan", "Rojas");

        Assert.Equal(["Juan Pérez"], await NamesAsync(_owner, "search=P%C3%A9rez%20%20Juan"));
    }

    // Criterion 9.
    [Fact]
    public async Task Order_is_stable_between_pages()
    {
        foreach ((string first, string last) in new[] { ("Zoe", "Álvarez"), ("Ana", "Zea"), ("Eva", "Ruiz"), ("Eva", "Ruiz"), ("Ana", "álvarez") })
        {
            await CreatePlayerAsync(_tenant, first, last);
        }

        var items = new List<JsonElement>();
        for (int page = 1; page <= 5; page++)
        {
            JsonElement result = await PageAsync(_owner, $"page={page}&pageSize=1");
            Assert.Equal(5, result.GetProperty("totalPages").GetInt32());
            items.Add(Assert.Single(result.GetProperty("items").EnumerateArray()));
        }

        Assert.Equal(["Ana álvarez", "Zoe Álvarez", "Eva Ruiz", "Eva Ruiz", "Ana Zea"], items.Select(i => i.GetProperty("fullName").GetString()));
        Assert.Equal(5, items.Select(i => i.GetProperty("id").GetGuid()).Distinct().Count());
    }

    // Criterion 10.
    [Theory]
    [InlineData("status=OTHER")]
    [InlineData("status=0")]
    [InlineData("status=ACTIVE,")]
    [InlineData("search=a%00b")]
    public async Task Invalid_parameters_are_rejected(string query)
    {
        using HttpResponseMessage response = await GetAsync(_owner, $"{Url(_tenant)}?{query}");

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
    }

    // Criterion 10.
    [Theory]
    [InlineData(100, HttpStatusCode.OK)]
    [InlineData(101, HttpStatusCode.BadRequest)]
    public async Task Search_has_a_maximum_length(int length, HttpStatusCode status)
    {
        using HttpResponseMessage response = await GetAsync(_owner, $"{Url(_tenant)}?search={new string('a', length)}");

        Assert.Equal(status, response.StatusCode);
    }

    // Criterion 11.
    [Fact]
    public async Task Only_players_are_listed()
    {
        Guid player = await CreatePlayerAsync(_tenant, "Juan", "Pérez");
        Guid guardian = await CreatePersonAsync(_tenant, "María", "Gómez");
        await LinkAsync(_tenant, guardian, player, "MOTHER", true);

        Assert.Equal(["Juan Pérez"], await NamesAsync(_owner, ""));
        Assert.Empty(await NamesAsync(_owner, "search=maria"));
        using HttpResponseMessage response = await GetAsync(_owner, $"{Url(_tenant)}/{guardian}");
        await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
    }

    // Criterion 12.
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

    private static string Url(Guid tenant) => $"/api/v1/tenants/{tenant}/players";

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

    private async Task<JsonElement> ProfileAsync(Guid user, Guid player)
    {
        using HttpResponseMessage response = await GetAsync(user, $"{Url(_tenant)}/{player}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private async Task<JsonElement> PageAsync(Guid user, string query)
    {
        using HttpResponseMessage response = await GetAsync(user, $"{Url(_tenant)}?{query}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private async Task<List<string>> NamesAsync(Guid user, string query) =>
        [.. (await PageAsync(user, query)).GetProperty("items").EnumerateArray().Select(i => i.GetProperty("fullName").GetString()!)];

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
            insert into auth.users (id, email) values ('{user}', '{user:N}@search.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }

    private async Task<Guid> CreatePersonAsync(Guid tenant, string first, string last, string? document = null, string? phone = null)
    {
        var id = Guid.CreateVersion7();
        string documentSql = document is null ? "null, null" : $"'TI', '{document}'";
        string phoneSql = phone is null ? "null" : $"'{phone}'";
        await _db.ExecuteAsync($"insert into public.people (id, tenant_id, first_name, last_name, birth_date, document_type, document_number, phone) values ('{id}', '{tenant}', '{first}', '{last}', '2016-05-14', {documentSql}, {phoneSql})");
        return id;
    }

    private async Task<Guid> CreatePlayerAsync(Guid tenant, string first, string last, string status = "ACTIVE", string? document = null)
    {
        Guid player = await CreatePersonAsync(tenant, first, last, document);
        await _db.ExecuteAsync($"insert into public.players (tenant_id, person_id, status, joined_at) values ('{tenant}', '{player}', '{status}', '2026-01-01')");
        return player;
    }

    private Task ConsentAsync(Guid tenant, Guid subject, Guid grantor, string purpose, string? revokedAt) =>
        _db.ExecuteAsync($"insert into public.data_consents (id, tenant_id, subject_person_id, granted_by_person_id, purpose, policy_version, channel, granted_at, revoked_at) values ('{Guid.CreateVersion7()}', '{tenant}', '{subject}', '{grantor}', '{purpose}', '1.0', 'APP', now(), {revokedAt ?? "null"})");

    // Oracle: PostgreSQL's age() on the academy's today.
    private async Task<int> AgeAsync(Guid tenant, string birthDate) =>
        await _db.ScalarAsync<int>($"select extract(year from age((now() at time zone t.timezone)::date, date '{birthDate}'))::int from public.tenants t where t.id = '{tenant}'");

    private Task LinkAsync(Guid tenant, Guid guardian, Guid player, string relationship, bool primary)
    {
        string isPrimary = primary ? "true" : "false";
        return _db.ExecuteAsync($"""
            insert into public.guardians (tenant_id, person_id, notify_channel) values ('{tenant}', '{guardian}', 'EMAIL');
            insert into public.guardian_links (tenant_id, guardian_id, player_id, relationship, is_primary) values ('{tenant}', '{guardian}', '{player}', '{relationship}', {isPrimary});
            """);
    }
}
