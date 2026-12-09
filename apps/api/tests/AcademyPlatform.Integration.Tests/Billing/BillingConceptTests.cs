using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.Billing;

/// <summary>HU-04.01: billing concepts, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class BillingConceptTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _admin;

    public BillingConceptTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _admin = await CreateMemberAsync(_tenant, "ADMIN");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // [Int] Criterion 1: created active, with a code generated from the name.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    public async Task Creates_an_active_concept_with_its_code(string role)
    {
        Guid user = role == "ADMIN" ? _admin : await CreateMemberAsync(_tenant, role);

        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Post, Url(_tenant), Concept("Mensualidad Sub-10"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("MENSUALIDAD_SUB_10", body.GetProperty("code").GetString());
        Assert.Equal("Mensualidad Sub-10", body.GetProperty("name").GetString());
        Assert.Equal("MONTHLY_FEE", body.GetProperty("category").GetString());
        Assert.Equal("MONTHLY", body.GetProperty("billingPeriod").GetString());
        Assert.Equal(80000m, body.GetProperty("defaultPrice").GetDecimal());
        Assert.True(body.GetProperty("isActive").GetBoolean());
        Assert.Equal(1, await CountAsync($"billing_concepts where id = '{body.GetProperty("id").GetGuid()}' and tenant_id = '{_tenant}' and created_by = '{user}'"));
    }

    // [Int] Criterion 2: the same name gets another code; the code does not change on rename.
    [Fact]
    public async Task A_repeated_name_gets_another_code()
    {
        Assert.Equal("INSCRIPCION_2027", (await CreateAsync("Inscripción 2027")).Code);
        Assert.Equal("INSCRIPCION_2027_2", (await CreateAsync("Inscripción 2027")).Code);
        (Guid id, string code) = await CreateAsync("  inscripcion · 2027  ");
        Assert.Equal("INSCRIPCION_2027_3", code);

        using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Patch, Url(_tenant, id),
            new JsonObject { ["name"] = "Matrícula", ["defaultPrice"] = 55000, ["isActive"] = false });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Matrícula|INSCRIPCION_2027_3|55000.00|false|MONTHLY_FEE", await RowAsync(id));
    }

    // [Int] Contract: 400 VALIDATION_ERROR; nothing is saved.
    [Theory]
    [InlineData("""{"name":" ","category":"OTHER","billingPeriod":"ONCE","defaultPrice":1}""", "name")]
    [InlineData("""{"name":"Uniforme","category":"OTHER","billingPeriod":"ONCE","defaultPrice":-1}""", "defaultPrice")]
    [InlineData("""{"name":"Uniforme","billingPeriod":"ONCE","defaultPrice":1}""", "category")]
    [InlineData("""{"name":"Uniforme","category":"OTHER","billingPeriod":"WEEKLY","defaultPrice":1}""", null)]
    public async Task Invalid_data_is_rejected(string json, string? field)
    {
        using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), JsonNode.Parse(json)!.AsObject());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
        if (field is not null)
        {
            Assert.Contains(field, body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
        }

        Assert.Equal(0, await CountAsync($"billing_concepts where tenant_id = '{_tenant}'"));
    }

    // [Int] Criterion 8: whole pesos only, so charges and payments add up; trailing zeros are not cents.
    [Fact]
    public async Task A_price_with_cents_is_rejected()
    {
        (Guid id, _) = await CreateAsync("Torneo");
        string before = await RowAsync(id);
        JsonObject create = Concept("Uniforme");
        create["defaultPrice"] = 80000.50m;

        foreach ((HttpMethod method, string url, JsonObject body) in ((HttpMethod, string, JsonObject)[])
            [(HttpMethod.Post, Url(_tenant), create), (HttpMethod.Patch, Url(_tenant, id), new JsonObject { ["defaultPrice"] = 0.01m })])
        {
            using HttpResponseMessage response = await SendAsync(_admin, method, url, body);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            JsonElement problem = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Contains("defaultPrice", problem.GetProperty("errors").EnumerateObject().Select(p => p.Name));
        }

        Assert.Equal(before, await RowAsync(id));
        Assert.Equal(1, await CountAsync($"billing_concepts where tenant_id = '{_tenant}'"));
        using HttpResponseMessage zeros = await SendAsync(_admin, HttpMethod.Patch, Url(_tenant, id), new JsonObject { ["defaultPrice"] = 0.00m });
        Assert.Equal(HttpStatusCode.OK, zeros.StatusCode);
    }

    // [Int] Criterion 5: an unused concept is soft deleted, leaves the list and frees its code.
    [Fact]
    public async Task An_unused_concept_is_deleted()
    {
        (Guid id, _) = await CreateAsync("Torneo");
        await CreateAsync("Arbitraje");

        using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Delete, Url(_tenant, id));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(["Arbitraje"], await NamesAsync(_admin, _tenant));
        Assert.Equal(1, await CountAsync($"billing_concepts where id = '{id}' and deleted_at is not null and deleted_by = '{_admin}'"));
        using HttpResponseMessage again = await SendAsync(_admin, HttpMethod.Delete, Url(_tenant, id));
        await AssertProblemAsync(again, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        Assert.Equal("TORNEO", (await CreateAsync("Torneo")).Code);
    }

    // [Int] Criterion 6: STAFF only lists; VIEWER cannot list; neither writes, through the API or the database.
    [Theory]
    [InlineData("STAFF", HttpStatusCode.OK, 1)]
    [InlineData("VIEWER", HttpStatusCode.Forbidden, 0)]
    public async Task Other_roles_cannot_manage_them(string role, HttpStatusCode list, int visible)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        (Guid id, _) = await CreateAsync("Torneo");
        string before = await RowAsync(id);

        using HttpResponseMessage get = await SendAsync(user, HttpMethod.Get, Url(_tenant));
        Assert.Equal(list, get.StatusCode);
        foreach ((HttpMethod method, string url, JsonObject? body) in ((HttpMethod, string, JsonObject?)[])
            [(HttpMethod.Post, Url(_tenant), Concept("Otro")), (HttpMethod.Patch, Url(_tenant, id), new JsonObject { ["isActive"] = false }), (HttpMethod.Delete, Url(_tenant, id), null)])
        {
            using HttpResponseMessage response = await SendAsync(user, method, url, body);
            await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        }

        Assert.Equal(visible, await SqlAsync(user, _tenant, "select count(*) from public.billing_concepts"));
        Assert.Equal(0, await SqlAsync(user, _tenant, Update(_tenant)));
        Assert.Equal("42501", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(user, _tenant, Insert(_tenant)))).SqlState);
        Assert.Equal(before, await RowAsync(id));
    }

    // [Int] A cannot read or write B's concepts, through the API (404) or the database (RLS of billing_concepts).
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        using HttpResponseMessage saved = await SendAsync(adminB, HttpMethod.Post, Url(tenantB), Concept("Torneo"));
        Guid conceptB = (await saved.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        string before = await RowAsync(conceptB);
        Assert.Equal("TORNEO", (await CreateAsync("Torneo")).Code); // codes are per academy

        Assert.Equal(["Torneo"], await NamesAsync(_admin, _tenant));
        using HttpResponseMessage listB = await SendAsync(_admin, HttpMethod.Get, Url(tenantB));
        await AssertProblemAsync(listB, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        foreach (Guid tenant in (Guid[])[_tenant, tenantB])
        {
            using HttpResponseMessage change = await SendAsync(_admin, HttpMethod.Patch, Url(tenant, conceptB), new JsonObject { ["isActive"] = false });
            await AssertProblemAsync(change, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
            using HttpResponseMessage delete = await SendAsync(_admin, HttpMethod.Delete, Url(tenant, conceptB));
            await AssertProblemAsync(delete, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
            Assert.Equal(0, await SqlAsync(_admin, tenant, $"select count(*) from public.billing_concepts where tenant_id = '{tenantB}'"));
            Assert.Equal(0, await SqlAsync(_admin, tenant, Update(tenantB)));
            await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_admin, tenant, Insert(tenantB)));
        }

        Assert.Equal(before, await RowAsync(conceptB));
        Assert.Equal(1, await SqlAsync(_admin, _tenant, Insert(_tenant)));
    }

    private static string Url(Guid tenant) => $"/api/v1/tenants/{tenant}/billing-concepts";

    private static string Url(Guid tenant, Guid concept) => $"{Url(tenant)}/{concept}";

    private static JsonObject Concept(string name) =>
        new() { ["name"] = name, ["category"] = "MONTHLY_FEE", ["billingPeriod"] = "MONTHLY", ["defaultPrice"] = 80000 };

    private static string Insert(Guid tenant) =>
        $"with i as (insert into public.billing_concepts (id, tenant_id, code, name, category, billing_period, default_price) values ('{Guid.CreateVersion7()}', '{tenant}', 'SQL', 'Sql', 'OTHER', 'ONCE', 1) returning 1) select count(*) from i";

    private static string Update(Guid tenant) =>
        $"with u as (update public.billing_concepts set default_price = 1 where tenant_id = '{tenant}' returning 1) select count(*) from u";

    private async Task<HttpResponseMessage> SendAsync(Guid user, HttpMethod method, string url, JsonObject? body = null)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        using var request = new HttpRequestMessage(method, url) { Content = body is null ? null : JsonContent.Create(body) };
        return await client.SendAsync(request);
    }

    private async Task<(Guid Id, string Code)> CreateAsync(string name)
    {
        using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Concept(name));
        Assert.True(response.StatusCode == HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return (body.GetProperty("id").GetGuid(), body.GetProperty("code").GetString()!);
    }

    private async Task<string[]> NamesAsync(Guid user, Guid tenant)
    {
        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Get, Url(tenant));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement page = await response.Content.ReadFromJsonAsync<JsonElement>();
        return [.. page.GetProperty("items").EnumerateArray().Select(c => c.GetProperty("name").GetString()!)];
    }

    private async Task<string> RowAsync(Guid concept) =>
        await _db.ScalarAsync<string>($"select concat_ws('|', name, code, default_price, is_active::text, category) from public.billing_concepts where id = '{concept}'") ?? "";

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
            insert into auth.users (id, email) values ('{user}', '{user:N}@concepts.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }

    private Task<long> SqlAsync(Guid user, Guid tenant, string sql) =>
        _db.ScalarAsync<long>($"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{tenant}'; {sql}", _db.AppApiConnectionString);

    private Task<long> CountAsync(string from) => _db.ScalarAsync<long>($"select count(*) from public.{from}");
}
