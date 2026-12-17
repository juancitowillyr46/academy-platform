using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AcademyPlatform.Integration.Tests.Tenancy;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-04.12: the adults of the academy by their document.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class FindPersonByDocumentTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _staff;

    public FindPersonByDocumentTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _staff = await CreateMemberAsync(_tenant, "STAFF");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // [Int] Criterion 3: the adult with that document, guardian or not, and the adults with the number under another type.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    [InlineData("STAFF")]
    public async Task Finds_adults_by_document(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        Guid guardian = await CreatePersonAsync(_tenant, "María", "CC", "AB123", null);
        Guid child = await CreatePersonAsync(_tenant, "Juan", "TI", "555", "2016-05-14");
        await ExecuteAsync($"insert into public.guardians (person_id, tenant_id, notify_channel) values ('{guardian}', '{_tenant}', 'EMAIL')");
        await ExecuteAsync($"insert into public.players (person_id, tenant_id, status, joined_at) values ('{child}', '{_tenant}', 'ACTIVE', '2026-01-01')");
        await ExecuteAsync($"insert into public.guardian_links (tenant_id, guardian_id, player_id, relationship, is_primary, receives_notifications, is_emergency_contact) values ('{_tenant}', '{guardian}', '{child}', 'MOTHER', true, true, false)");
        Guid adultPlayer = await CreatePersonAsync(_tenant, "Andrés", "CC", "777", "1990-01-01");
        await ExecuteAsync($"insert into public.players (person_id, tenant_id, status, joined_at) values ('{adultPlayer}', '{_tenant}', 'ACTIVE', '2026-01-01')");
        await CreatePersonAsync(_tenant, "Pedro", "CE", "999", null);
        Guid deleted = await CreatePersonAsync(_tenant, "Luis", "CC", "888", null);
        await ExecuteAsync($"update public.people set deleted_at = now() where id = '{deleted}'");

        using var expected = JsonDocument.Parse($$$"""
            {"exact":{"id":"{{{guardian}}}","firstName":"María","lastName":"Gómez","documentType":"CC","phoneEnding":"0001","isPlayer":false,"isGuardian":true,"players":[{"firstName":"Juan","relationship":"MOTHER"}]},"otherTypes":[]}
            """);
        JsonElement found = await FindAsync(user, "CC", "ab123");
        Assert.True(JsonElement.DeepEquals(expected.RootElement, found), found.ToString());

        JsonElement player = (await FindAsync(user, "CC", "777")).GetProperty("exact");
        Assert.Equal((adultPlayer, true, false, 0), (player.GetProperty("id").GetGuid(), player.GetProperty("isPlayer").GetBoolean(), player.GetProperty("isGuardian").GetBoolean(), player.GetProperty("players").GetArrayLength()));

        JsonElement other = await FindAsync(user, "CC", "999");
        Assert.Equal(JsonValueKind.Null, other.GetProperty("exact").ValueKind);
        Assert.Equal(("Pedro", "CE"), (other.GetProperty("otherTypes")[0].GetProperty("firstName").GetString(), other.GetProperty("otherTypes")[0].GetProperty("documentType").GetString()));

        // A minor, a deleted person and an unknown number look the same.
        foreach ((string type, string number) in ((string, string)[])[("TI", "555"), ("CC", "555"), ("CC", "888"), ("CC", "000")])
        {
            JsonElement nobody = await FindAsync(user, type, number);
            Assert.Equal((JsonValueKind.Null, 0), (nobody.GetProperty("exact").ValueKind, nobody.GetProperty("otherTypes").GetArrayLength()));
        }
    }

    // Contract: 400, 401 and 403.
    [Theory]
    [InlineData("STAFF", "documentNumber=42123456", HttpStatusCode.BadRequest, "VALIDATION_ERROR")]
    [InlineData("STAFF", "documentType=XX&documentNumber=42123456", HttpStatusCode.BadRequest, "VALIDATION_ERROR")]
    [InlineData("STAFF", "documentType=CC&documentNumber=%00", HttpStatusCode.BadRequest, "VALIDATION_ERROR")]
    [InlineData("VIEWER", "documentType=CC&documentNumber=42123456", HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE")]
    [InlineData(null, "documentType=CC&documentNumber=42123456", HttpStatusCode.Unauthorized, "UNAUTHENTICATED")]
    public async Task Invalid_or_forbidden_lookups(string? role, string query, HttpStatusCode status, string code)
    {
        Guid? user = role is null ? null : await CreateMemberAsync(_tenant, role);

        using HttpResponseMessage response = await GetAsync(user, _tenant, query);

        await AssertProblemAsync(response, status, code);
    }

    // [Int] Criterion 3: A cannot read B.
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        await CreatePersonAsync(tenantB, "María", "CC", "42123456", null);
        await CreatePersonAsync(tenantB, "Pedro", "CE", "42123456", null);

        JsonElement fromA = await FindAsync(_staff, "CC", "42123456");
        using HttpResponseMessage inB = await GetAsync(_staff, tenantB, "documentType=CC&documentNumber=42123456");

        Assert.Equal((JsonValueKind.Null, 0), (fromA.GetProperty("exact").ValueKind, fromA.GetProperty("otherTypes").GetArrayLength()));
        await AssertProblemAsync(inB, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
    }

    // [Int] HU-02.24 criterion 12: both branches have only an ending, or null.
    [Fact]
    public async Task Lookup_returns_only_phone_endings_in_exact_and_other_types()
    {
        await CreatePersonAsync(_tenant, "Ana", "CC", "999", null);
        await CreatePersonAsync(_tenant, "Pedro", "CE", "999", null);
        Guid noPhone = await CreatePersonAsync(_tenant, "Luis", "PA", "999", null);
        await ExecuteAsync($"update public.people set phone=null where id='{noPhone}'");
        JsonElement body = await FindAsync(_staff, "CC", "999");
        Assert.Equal("0001", body.GetProperty("exact").GetProperty("phoneEnding").GetString());
        JsonElement[] found = [body.GetProperty("exact"), .. body.GetProperty("otherTypes").EnumerateArray()];
        foreach (JsonElement person in found)
        {
            Assert.False(person.TryGetProperty("phone", out _));
            Assert.Equal(person.GetProperty("id").GetGuid() == noPhone ? null : "0001", person.GetProperty("phoneEnding").GetString());
        }

        Assert.DoesNotContain("+573100000001", body.GetRawText(), StringComparison.Ordinal);
        JsonElement withoutPhone = (await FindAsync(_staff, "PA", "999")).GetProperty("exact");
        Assert.Equal(JsonValueKind.Null, withoutPhone.GetProperty("phoneEnding").ValueKind);
        Assert.False(withoutPhone.TryGetProperty("phone", out _));
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private async Task<HttpResponseMessage> GetAsync(Guid? user, Guid tenant, string query)
    {
        HttpClient client = _factory.CreateClient();
        if (user is { } id)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(id));
        }

        return await client.GetAsync(new Uri($"/api/v1/tenants/{tenant}/people/by-document?{query}", UriKind.Relative));
    }

    private async Task<JsonElement> FindAsync(Guid user, string type, string number)
    {
        using HttpResponseMessage response = await GetAsync(user, _tenant, $"documentType={type}&documentNumber={number}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private async Task<Guid> CreatePersonAsync(Guid tenant, string firstName, string type, string number, string? birthDate)
    {
        var id = Guid.CreateVersion7();
        string birth = birthDate is null ? "null" : $"'{birthDate}'";
        await ExecuteAsync($"insert into public.people (id, tenant_id, first_name, last_name, document_type, document_number, phone, birth_date) values ('{id}', '{tenant}', '{firstName}', 'Gómez', '{type}', '{number}', '+573100000001', {birth})");
        return id;
    }

    private Task ExecuteAsync(string sql) => _db.ExecuteAsync(sql);

    private async Task<Guid> CreateTenantAsync()
    {
        var id = Guid.CreateVersion7();
        await ExecuteAsync($"insert into public.tenants (id, name, slug, business_type, status) values ('{id}', 'Club', 't-{id:N}', 'ACADEMY', 'ACTIVE')");
        return id;
    }

    private async Task<Guid> CreateMemberAsync(Guid tenant, string role)
    {
        var user = Guid.CreateVersion7();
        await ExecuteAsync($"""
            insert into auth.users (id, email) values ('{user}', '{user:N}@people.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }
}
