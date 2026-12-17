using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AcademyPlatform.Integration.Tests.Tenancy;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-02.24 criterion 11: availability reveals only whether another live guardian uses the phone.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class CheckGuardianPhoneTests : IAsyncLifetime, IDisposable
{
    private const string Phone = "+573101111111";
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _staff;

    public CheckGuardianPhoneTests(DatabaseFixture db)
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

    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    [InlineData("STAFF")]
    public async Task Authorized_roles_get_only_availability_and_can_exclude_a_person(string role)
    {
        Guid user = await MemberAsync(_tenant, role);
        Guid guardian = await PersonAsync(_tenant, Phone, guardian: true);
        await AssertUseAsync(user, _tenant, Phone, null, expected: true);
        await AssertUseAsync(user, _tenant, Phone, guardian, expected: false);
        await PersonAsync(_tenant, Phone, guardian: true);
        await AssertUseAsync(user, _tenant, Phone, guardian, expected: true);
    }

    [Fact]
    public async Task Players_deleted_people_and_deleted_guardian_roles_do_not_reserve_phones()
    {
        await PersonAsync(_tenant, "+573102222222", guardian: false);
        Guid deletedPerson = await PersonAsync(_tenant, "+573103333333", guardian: true);
        Guid deletedRole = await PersonAsync(_tenant, "+573104444444", guardian: true);
        await _db.ExecuteAsync($"update public.people set deleted_at=now() where id='{deletedPerson}'; update public.guardians set deleted_at=now() where person_id='{deletedRole}'");
        foreach (string phone in new[] { "+573102222222", "+573103333333", "+573104444444", "+573105555555" })
        {
            await AssertUseAsync(_staff, _tenant, phone, null, expected: false);
        }
    }

    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await TenantAsync();
        Guid staffB = await MemberAsync(tenantB, "STAFF");
        await PersonAsync(tenantB, Phone, guardian: true);
        await AssertUseAsync(staffB, tenantB, Phone, null, expected: true);
        await AssertUseAsync(_staff, _tenant, Phone, null, expected: false);
        using HttpResponseMessage foreign = await GetAsync(_staff, tenantB, Phone);
        await AssertProblemAsync(foreign, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        Assert.Equal(1, await _db.ScalarAsync<long>($"select count(*) from public.guardians where tenant_id='{tenantB}'"));
    }

    [Fact]
    public async Task Viewer_cannot_check_a_phone()
    {
        Guid viewer = await MemberAsync(_tenant, "VIEWER");
        using HttpResponseMessage response = await GetAsync(viewer, _tenant, Phone);
        await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("3101111111")]
    [InlineData("+57310abc111")]
    public async Task Invalid_phones_are_reported_on_the_field(string? phone)
    {
        using HttpResponseMessage response = await GetAsync(_staff, _tenant, phone);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
        Assert.Equal(["phone"], body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
    }

    private async Task AssertUseAsync(Guid user, Guid tenant, string phone, Guid? except, bool expected)
    {
        using HttpResponseMessage response = await GetAsync(user, tenant, phone, except);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(["inUse"], body.EnumerateObject().Select(p => p.Name));
        Assert.Equal(expected, body.GetProperty("inUse").GetBoolean());
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private async Task<HttpResponseMessage> GetAsync(Guid user, Guid tenant, string? phone, Guid? except = null)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        string query = phone is null ? "" : $"phone={Uri.EscapeDataString(phone)}";
        if (except is { } id)
        {
            query += $"&exceptPersonId={id}";
        }
        return await client.GetAsync(new Uri($"/api/v1/tenants/{tenant}/guardians/phone-in-use?{query}", UriKind.Relative));
    }

    private async Task<Guid> PersonAsync(Guid tenant, string phone, bool guardian)
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.people(id,tenant_id,first_name,last_name,phone) values('{id}','{tenant}','Prueba','Acudiente','{phone}')");
        string table = guardian ? "guardians" : "players";
        string columns = guardian ? ", notify_channel" : ", status, joined_at";
        string values = guardian ? ", 'WHATSAPP'" : ", 'ACTIVE', '2026-01-01'";
        await _db.ExecuteAsync($"insert into public.{table}(person_id,tenant_id{columns}) values('{id}','{tenant}'{values})");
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
        await _db.ExecuteAsync($"insert into auth.users(id,email) values('{id}','{id:N}@phone.test'); insert into public.tenant_members(id,tenant_id,user_id,role,status) values('{Guid.CreateVersion7()}','{tenant}','{id}','{role}','ACTIVE')");
        return id;
    }
}
