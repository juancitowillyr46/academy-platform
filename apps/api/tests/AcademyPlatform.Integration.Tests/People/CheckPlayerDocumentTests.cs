using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AcademyPlatform.Integration.Tests.Tenancy;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-02.25 criteria 1 to 3: player documents reveal only availability within the academy.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class CheckPlayerDocumentTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _staff;

    public CheckPlayerDocumentTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await TenantAsync();
        _staff = await MemberAsync(_tenant, "STAFF");
    }

    public Task DisposeAsync() => Task.CompletedTask;
    public void Dispose() => _factory.Dispose();

    // [Int] Criterion 1: roles, normalized letters, minors and self exclusion.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    [InlineData("STAFF")]
    public async Task Authorized_roles_check_normalized_documents_and_exclude_the_player(string role)
    {
        Guid user = await MemberAsync(_tenant, role);
        Guid player = await PersonAsync(_tenant, "PA", "ABC123");
        await AssertUseAsync(user, _tenant, "PA", " abc123 ", null, true, null);
        await AssertUseAsync(user, _tenant, "PA", "abc123", player, false, null);
    }

    // [Int] Criterion 1: both person and player role must be live, irrespective of age or status.
    [Fact]
    public async Task Guardian_only_and_deleted_people_or_players_do_not_reserve_documents()
    {
        await PersonAsync(_tenant, "CC", "10001", player: false);
        Guid person = await PersonAsync(_tenant, "TI", "10002");
        Guid role = await PersonAsync(_tenant, "TI", "10003");
        await _db.ExecuteAsync($"update public.people set deleted_at=now() where id='{person}'; update public.players set deleted_at=now() where person_id='{role}'");
        await AssertUseAsync(_staff, _tenant, "CC", "10001", null, false, null);
        await AssertUseAsync(_staff, _tenant, "TI", "10002", null, false, null);
        await AssertUseAsync(_staff, _tenant, "TI", "10003", null, false, null);
    }

    // [Int] Criterion 2: one other type suffices; exact matches take priority.
    [Fact]
    public async Task Other_types_are_advisory_and_exact_matches_take_priority()
    {
        Guid rc = await PersonAsync(_tenant, "RC", "20001");
        await AssertUseAsync(_staff, _tenant, "TI", "20001", null, false, "RC");
        await AssertUseAsync(_staff, _tenant, "TI", "20001", rc, false, null);
        await PersonAsync(_tenant, "CC", "20001");
        using (HttpResponseMessage response = await GetAsync(_staff, _tenant, "TI", "20001"))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.False(body.GetProperty("inUse").GetBoolean());
            Assert.True(body.GetProperty("otherType").GetString() is "RC" or "CC");
        }
        await PersonAsync(_tenant, "TI", "20001");
        await AssertUseAsync(_staff, _tenant, "TI", "20001", null, true, null);
        await AssertUseAsync(_staff, _tenant, "TI", "20002", null, false, null);
    }

    // [Int] Criterion 3: academy A cannot discover B's players through its own or B's route.
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await TenantAsync();
        Guid staffB = await MemberAsync(tenantB, "STAFF");
        await PersonAsync(tenantB, "TI", "30001");
        await AssertUseAsync(staffB, tenantB, "TI", "30001", null, true, null);
        await AssertUseAsync(_staff, _tenant, "TI", "30001", null, false, null);
        await AssertUseAsync(_staff, _tenant, "RC", "30001", null, false, null);
        using HttpResponseMessage response = await GetAsync(_staff, tenantB, "TI", "30001");
        await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        Assert.Equal(1, await _db.ScalarAsync<long>($"select count(*) from public.players where tenant_id='{tenantB}'"));
    }

    // [Int] Criterion 3.
    [Fact]
    public async Task Viewer_cannot_check_a_document()
    {
        Guid viewer = await MemberAsync(_tenant, "VIEWER");
        using HttpResponseMessage response = await GetAsync(viewer, _tenant, "TI", "30001");
        await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
    }

    // [Int] Criterion 3: same input validation as FindPersonByDocument.
    [Theory]
    [InlineData("XX", "30001")]
    [InlineData("TI", null)]
    [InlineData("TI", "\0")]
    public async Task Invalid_documents_are_rejected(string type, string? number)
    {
        using HttpResponseMessage response = await GetAsync(_staff, _tenant, type, number);
        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
    }

    private async Task AssertUseAsync(Guid user, Guid tenant, string type, string number, Guid? except, bool expected, string? other)
    {
        using HttpResponseMessage response = await GetAsync(user, tenant, type, number, except);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(["inUse", "otherType"], body.EnumerateObject().Select(p => p.Name));
        Assert.Equal(expected, body.GetProperty("inUse").GetBoolean());
        Assert.Equal(other, body.GetProperty("otherType").GetString());
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private async Task<HttpResponseMessage> GetAsync(Guid user, Guid tenant, string type, string? number, Guid? except = null)
    {
        using HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        string query = $"documentType={Uri.EscapeDataString(type)}&documentNumber={Uri.EscapeDataString(number ?? "")}";
        if (except is { } id)
        {
            query += $"&exceptPlayerId={id}";
        }
        return await client.GetAsync(new Uri($"/api/v1/tenants/{tenant}/players/document-in-use?{query}", UriKind.Relative));
    }

    private async Task<Guid> PersonAsync(Guid tenant, string type, string number, bool player = true)
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.people(id,tenant_id,first_name,last_name,document_type,document_number,birth_date) values('{id}','{tenant}','Prueba','Documento','{type}','{number}','2015-01-01')");
        string role = player
            ? $"insert into public.players(person_id,tenant_id,status,joined_at) values('{id}','{tenant}','ACTIVE','2026-01-01')"
            : $"insert into public.guardians(person_id,tenant_id,notify_channel) values('{id}','{tenant}','WHATSAPP')";
        await _db.ExecuteAsync(role);
        return id;
    }

    private async Task<Guid> TenantAsync()
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenants(id,name,slug,business_type,status) values('{id}','Club','t-{id:N}','ACADEMY','ACTIVE')");
        return id;
    }

    private async Task<Guid> MemberAsync(Guid tenant, string role)
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into auth.users(id,email) values('{id}','{id:N}@document.test'); insert into public.tenant_members(id,tenant_id,user_id,role,status) values('{Guid.CreateVersion7()}','{tenant}','{id}','{role}','ACTIVE')");
        return id;
    }
}
