using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.Billing;

/// <summary>HU-04.02: enrollment packages (and HU-04.01 criteria 3 and 4, concepts in use), through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class EnrollmentPackageTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _admin;
    private Guid _monthly;
    private Guid _once;

    public EnrollmentPackageTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _admin = await CreateMemberAsync(_tenant, "ADMIN");
        _monthly = await CreateConceptAsync(_admin, _tenant, "Mensualidad", "MONTHLY", 80000);
        _once = await CreateConceptAsync(_admin, _tenant, "Uniforme", "ONCE", 120000);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // [Int] Criterion 1: created active; an item without price uses the list price; quantity defaults to 1.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    public async Task Creates_an_active_package(string role)
    {
        Guid user = role == "ADMIN" ? _admin : await CreateMemberAsync(_tenant, role);
        JsonObject request = Package("Promo enero", Item(_monthly, 60000, promoMonths: 3), Item(_once));
        request["description"] = "Primeros 3 meses";
        request["validFrom"] = "2027-01-01";
        request["validTo"] = "2027-01-31";

        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Post, Url(_tenant), request);

        Assert.True(response.StatusCode == HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.GetProperty("isActive").GetBoolean());
        Assert.Equal("2027-01-01", body.GetProperty("validFrom").GetString());
        Assert.Equal(2, body.GetProperty("items").GetArrayLength());
        Assert.Equal($"{_monthly}|60000|3|1,{_once}|-|-|1", await ItemsAsync(body.GetProperty("id").GetGuid()));
        Assert.Equal(1, await CountAsync($"enrollment_packages where id = '{body.GetProperty("id").GetGuid()}' and tenant_id = '{_tenant}' and created_by = '{user}'"));
        Assert.Equal(2, await CountAsync($"package_items where tenant_id = '{_tenant}' and created_by = '{user}'"));
    }

    // [Int] Criterion 3: outside its dates (both ends included, empty = no limit) a package is not available.
    [Fact]
    public async Task Only_packages_in_their_dates_are_available()
    {
        string today = await _db.ScalarAsync<string>($"select to_char(now() at time zone timezone, 'YYYY-MM-DD') from public.tenants where id = '{_tenant}'") ?? "";
        await CreateAsync("Vencido", validTo: "2000-01-31");
        await CreateAsync("Futuro", validFrom: "2999-01-01");
        await CreateAsync("Solo hoy", validFrom: today, validTo: today);
        await CreateAsync("Sin fechas");

        Assert.Equal(["Sin fechas", "Solo hoy"], await NamesAsync(_admin, "?available=true"));
        Assert.Equal(["Futuro", "Sin fechas", "Solo hoy", "Vencido"], await NamesAsync(_admin));
    }

    // [Int] Criterion 4: a deactivated package is not available but stays in the full list.
    [Fact]
    public async Task A_deactivated_package_is_not_available()
    {
        Guid id = await CreateAsync("Promo");
        await CreateAsync("Otro");

        using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Patch, Url(_tenant, id), new JsonObject { ["isActive"] = false });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["Otro"], await NamesAsync(_admin, "?available=true"));
        Assert.Equal(["Otro", "Promo"], await NamesAsync(_admin));
        Assert.Equal(1, await CountAsync($"package_items where package_id = '{id}'"));
    }

    // [Int] Criterion 5: each package in the list brings its items, with the concept's name, period and list price.
    [Fact]
    public async Task The_list_brings_the_items()
    {
        using HttpResponseMessage saved = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Package("Completo", Item(_once, quantity: 2), Item(_monthly, 60000, promoMonths: 3)));
        Assert.Equal(HttpStatusCode.Created, saved.StatusCode);

        JsonElement[] items = [.. (await ListAsync(_admin)).Single().GetProperty("items").EnumerateArray()];

        Assert.Equal(["Mensualidad|MONTHLY|60000|80000|3|1", "Uniforme|ONCE||120000||2"], items.Select(i => string.Join('|',
            i.GetProperty("conceptName").GetString(), i.GetProperty("billingPeriod").GetString(), Number(i, "price"), Number(i, "listPrice"), Number(i, "promoMonths"), Number(i, "quantity"))));
    }

    // [Int] Criterion 6: a package with a deactivated concept is not available.
    [Fact]
    public async Task A_package_with_a_deactivated_concept_is_not_available()
    {
        await CreateAsync("Con uniforme", Item(_monthly), Item(_once));
        await CreateAsync("Solo mensualidad", Item(_monthly));

        using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Patch, ConceptUrl(_tenant, _once), new JsonObject { ["isActive"] = false });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["Solo mensualidad"], await NamesAsync(_admin, "?available=true"));
        Assert.Equal(["Con uniforme", "Solo mensualidad"], await NamesAsync(_admin));
    }

    // [Int] Criterion 7: STAFF only lists; VIEWER cannot list; neither writes, through the API or the database.
    [Theory]
    [InlineData("STAFF", HttpStatusCode.OK, 1)]
    [InlineData("VIEWER", HttpStatusCode.Forbidden, 0)]
    public async Task Other_roles_cannot_manage_them(string role, HttpStatusCode list, int visible)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        Guid id = await CreateAsync("Promo");

        using HttpResponseMessage get = await SendAsync(user, HttpMethod.Get, Url(_tenant));
        Assert.Equal(list, get.StatusCode);
        foreach ((HttpMethod method, string url, JsonObject? body) in ((HttpMethod, string, JsonObject?)[])
            [(HttpMethod.Post, Url(_tenant), Package("Otro", Item(_monthly))), (HttpMethod.Patch, Url(_tenant, id), new JsonObject { ["isActive"] = false }), (HttpMethod.Delete, Url(_tenant, id), null)])
        {
            using HttpResponseMessage response = await SendAsync(user, method, url, body);
            await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        }

        Assert.Equal(visible, await SqlAsync(user, _tenant, "select count(*) from public.enrollment_packages"));
        Assert.Equal(visible, await SqlAsync(user, _tenant, "select count(*) from public.package_items"));
        Assert.Equal(0, await SqlAsync(user, _tenant, UpdatePackages(_tenant)));
        Assert.Equal(0, await SqlAsync(user, _tenant, UpdateItems(_tenant)));
        Assert.Equal(0, await SqlAsync(user, _tenant, DeleteItems(_tenant)));
        Assert.Equal("42501", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(user, _tenant, InsertPackage(_tenant)))).SqlState);
        Assert.Equal("42501", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(user, _tenant, InsertItem(_tenant, id, _once)))).SqlState);
        Assert.Equal("Promo|true", await RowAsync(id));
        Assert.Equal(1, await CountAsync($"package_items where package_id = '{id}'"));
    }

    // [Int] Criterion 9: whole pesos only inside a package too; nothing is saved.
    [Fact]
    public async Task A_price_with_cents_is_rejected()
    {
        Guid id = await CreateAsync("Promo", Item(_monthly, 60000));
        string before = await ItemsAsync(id);

        foreach ((HttpMethod method, string url) in ((HttpMethod, string)[])[(HttpMethod.Post, Url(_tenant)), (HttpMethod.Patch, Url(_tenant, id))])
        {
            using HttpResponseMessage response = await SendAsync(_admin, method, url, Package("Con centavos", Item(_monthly, 80000.50m)));
            await AssertFieldAsync(response, "items[0].price");
        }

        Assert.Equal(before, await ItemsAsync(id));
        Assert.Equal("Promo|true", await RowAsync(id));
        Assert.Equal(1, await CountAsync($"enrollment_packages where tenant_id = '{_tenant}'"));
    }

    // [Int] Contract: shape and item rules answer 400 VALIDATION_ERROR naming the field; nothing is saved. MONTHLY and ONCE stand for the concept ids.
    [Theory]
    [InlineData("""{"name":" ","items":[{"conceptId":"MONTHLY"}]}""", "name")]
    [InlineData("""{"name":"P","items":[]}""", "items")]
    [InlineData("""{"name":"P","items":[{"conceptId":"MONTHLY"},{"conceptId":"MONTHLY"}]}""", "items")]
    [InlineData("""{"name":"P","validFrom":"2027-02-01","validTo":"2027-01-31","items":[{"conceptId":"MONTHLY"}]}""", "validTo")]
    [InlineData("""{"name":"P","items":[{"conceptId":"MONTHLY","price":-1}]}""", "items[0].price")]
    [InlineData("""{"name":"P","items":[{"conceptId":"MONTHLY","quantity":0}]}""", "items[0].quantity")]
    [InlineData("""{"name":"P","items":[{"conceptId":"MONTHLY","promoMonths":2}]}""", "items[0].price")]
    [InlineData("""{"name":"P","items":[{"conceptId":"MONTHLY","price":1,"promoMonths":0}]}""", "items[0].promoMonths")]
    [InlineData("""{"name":"P","items":[{"conceptId":"ONCE","price":1,"promoMonths":2}]}""", "items[0].promoMonths")]
    [InlineData("""{"name":"P","items":[{"conceptId":"01920000-0000-7000-8000-000000000000"}]}""", "items[0].conceptId")]
    public async Task Invalid_data_is_rejected(string json, string field)
    {
        JsonObject request = JsonNode.Parse(json.Replace("MONTHLY", _monthly.ToString(), StringComparison.Ordinal).Replace("ONCE", _once.ToString(), StringComparison.Ordinal))!.AsObject();

        using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), request);

        await AssertFieldAsync(response, field);
        Assert.Equal(0, await CountAsync($"enrollment_packages where tenant_id = '{_tenant}'"));
    }

    // [Int] Contract: a full PATCH replaces data and items; DELETE is a soft delete that keeps the items.
    [Fact]
    public async Task A_package_is_replaced_and_deleted()
    {
        Guid id = await CreateAsync("Promo", validTo: "2027-01-31", items: [Item(_monthly, 60000, promoMonths: 3)]);

        using HttpResponseMessage partial = await SendAsync(_admin, HttpMethod.Patch, Url(_tenant, id), new JsonObject { ["name"] = "Solo nombre" });
        await AssertFieldAsync(partial, "items");
        using HttpResponseMessage replaced = await SendAsync(_admin, HttpMethod.Patch, Url(_tenant, id), Package("Nuevo", Item(_monthly, quantity: 2), Item(_once, 100000)));

        Assert.True(replaced.StatusCode == HttpStatusCode.OK, await replaced.Content.ReadAsStringAsync());
        Assert.Equal(JsonValueKind.Null, (await replaced.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("validTo").ValueKind);
        Assert.Equal($"{_monthly}|-|-|2,{_once}|100000|-|1", await ItemsAsync(id));
        using HttpResponseMessage again = await SendAsync(_admin, HttpMethod.Patch, Url(_tenant, id), Package("Nuevo", Item(_once)));
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal($"{_once}|-|-|1", await ItemsAsync(id));

        using HttpResponseMessage deleted = await SendAsync(_admin, HttpMethod.Delete, Url(_tenant, id));

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Empty(await NamesAsync(_admin));
        Assert.Equal(1, await CountAsync($"enrollment_packages where id = '{id}' and deleted_by = '{_admin}'"));
        Assert.Equal(1, await CountAsync($"package_items where package_id = '{id}'"));
        using HttpResponseMessage gone = await SendAsync(_admin, HttpMethod.Delete, Url(_tenant, id));
        await AssertProblemAsync(gone, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
    }

    // [Int] HU-04.01, criteria 3 and 4: a concept of a package that is not deleted is not deleted nor changes its period; it can be deactivated.
    [Fact]
    public async Task A_concept_in_a_package_is_protected()
    {
        Guid id = await CreateAsync("Promo", Item(_monthly));

        using HttpResponseMessage delete = await SendAsync(_admin, HttpMethod.Delete, ConceptUrl(_tenant, _monthly));
        await AssertProblemAsync(delete, HttpStatusCode.Conflict, "CONCEPT_IN_USE");
        using HttpResponseMessage period = await SendAsync(_admin, HttpMethod.Patch, ConceptUrl(_tenant, _monthly), new JsonObject { ["billingPeriod"] = "ONCE" });
        await AssertProblemAsync(period, HttpStatusCode.Conflict, "CONCEPT_IN_USE");
        using HttpResponseMessage rest = await SendAsync(_admin, HttpMethod.Patch, ConceptUrl(_tenant, _monthly),
            new JsonObject { ["billingPeriod"] = "MONTHLY", ["isActive"] = false });
        Assert.Equal(HttpStatusCode.OK, rest.StatusCode);
        Assert.Equal(1, await CountAsync($"billing_concepts where id = '{_monthly}' and billing_period = 'MONTHLY' and deleted_at is null"));

        using HttpResponseMessage deleted = await SendAsync(_admin, HttpMethod.Delete, Url(_tenant, id));
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        using HttpResponseMessage free = await SendAsync(_admin, HttpMethod.Delete, ConceptUrl(_tenant, _monthly));
        Assert.Equal(HttpStatusCode.NoContent, free.StatusCode);
    }

    // [Int] A cannot read or write B's packages nor use its concepts, through the API or the database (RLS and composite keys).
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        Guid conceptB = await CreateConceptAsync(adminB, tenantB, "Torneo", "ONCE", 1000);
        using HttpResponseMessage saved = await SendAsync(adminB, HttpMethod.Post, Url(tenantB), Package("De B", Item(conceptB)));
        Guid packageB = (await saved.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        Guid packageA = await CreateAsync("De A");

        Assert.Equal(["De A"], await NamesAsync(_admin));
        using HttpResponseMessage listB = await SendAsync(_admin, HttpMethod.Get, Url(tenantB));
        await AssertProblemAsync(listB, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        using HttpResponseMessage createWithB = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Package("Con concepto de B", Item(conceptB)));
        await AssertFieldAsync(createWithB, "items[0].conceptId");
        using HttpResponseMessage changeWithB = await SendAsync(_admin, HttpMethod.Patch, Url(_tenant, packageA), Package("De A", Item(conceptB)));
        await AssertFieldAsync(changeWithB, "items[0].conceptId");
        foreach (Guid tenant in (Guid[])[_tenant, tenantB])
        {
            using HttpResponseMessage change = await SendAsync(_admin, HttpMethod.Patch, Url(tenant, packageB), new JsonObject { ["isActive"] = false });
            await AssertProblemAsync(change, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
            using HttpResponseMessage delete = await SendAsync(_admin, HttpMethod.Delete, Url(tenant, packageB));
            await AssertProblemAsync(delete, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
            Assert.Equal(0, await SqlAsync(_admin, tenant, $"select count(*) from public.enrollment_packages where tenant_id = '{tenantB}'"));
            Assert.Equal(0, await SqlAsync(_admin, tenant, $"select count(*) from public.package_items where tenant_id = '{tenantB}'"));
            Assert.Equal(0, await SqlAsync(_admin, tenant, UpdatePackages(tenantB)));
            Assert.Equal(0, await SqlAsync(_admin, tenant, UpdateItems(tenantB)));
            Assert.Equal(0, await SqlAsync(_admin, tenant, DeleteItems(tenantB)));
            await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_admin, tenant, InsertPackage(tenantB)));
            await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_admin, tenant, InsertItem(tenantB, packageB, conceptB)));
        }

        Assert.Equal("23503", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_admin, _tenant, InsertItem(_tenant, packageA, conceptB)))).SqlState);
        Assert.Equal("23503", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_admin, _tenant, InsertItem(_tenant, packageB, _once)))).SqlState);
        Assert.Equal("De B|true", await RowAsync(packageB));
        Assert.Equal(1, await CountAsync($"package_items where package_id = '{packageB}'"));
        Assert.Equal(1, await CountAsync($"package_items where package_id = '{packageA}'"));
        Assert.Equal(1, await SqlAsync(_admin, _tenant, InsertItem(_tenant, packageA, _once)));
    }

    private static string Url(Guid tenant) => $"/api/v1/tenants/{tenant}/enrollment-packages";

    private static string Url(Guid tenant, Guid package) => $"{Url(tenant)}/{package}";

    private static string ConceptUrl(Guid tenant, Guid concept) => $"/api/v1/tenants/{tenant}/billing-concepts/{concept}";

    private static JsonObject Item(Guid concept, decimal? price = null, int? promoMonths = null, int? quantity = null) =>
        new() { ["conceptId"] = concept, ["price"] = price, ["promoMonths"] = promoMonths, ["quantity"] = quantity };

    private static JsonObject Package(string name, params JsonObject[] items) =>
        new() { ["name"] = name, ["items"] = new JsonArray([.. items]) };

    private static string InsertPackage(Guid tenant) =>
        $"with i as (insert into public.enrollment_packages (id, tenant_id, name) values ('{Guid.CreateVersion7()}', '{tenant}', 'Sql') returning 1) select count(*) from i";

    private static string InsertItem(Guid tenant, Guid package, Guid concept) =>
        $"with i as (insert into public.package_items (package_id, concept_id, tenant_id) values ('{package}', '{concept}', '{tenant}') returning 1) select count(*) from i";

    private static string UpdatePackages(Guid tenant) =>
        $"with u as (update public.enrollment_packages set is_active = false where tenant_id = '{tenant}' returning 1) select count(*) from u";

    private static string UpdateItems(Guid tenant) =>
        $"with u as (update public.package_items set price = 1 where tenant_id = '{tenant}' returning 1) select count(*) from u";

    private static string DeleteItems(Guid tenant) =>
        $"with d as (delete from public.package_items where tenant_id = '{tenant}' returning 1) select count(*) from d";

    private static string Number(JsonElement item, string property) =>
        item.GetProperty(property) is { ValueKind: JsonValueKind.Number } value ? value.GetDecimal().ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) : "";

    private async Task<HttpResponseMessage> SendAsync(Guid user, HttpMethod method, string url, JsonObject? body = null)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        using var request = new HttpRequestMessage(method, url) { Content = body is null ? null : JsonContent.Create(body) };
        return await client.SendAsync(request);
    }

    private async Task<Guid> CreateConceptAsync(Guid user, Guid tenant, string name, string period, int price)
    {
        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Post, $"/api/v1/tenants/{tenant}/billing-concepts",
            new JsonObject { ["name"] = name, ["category"] = "OTHER", ["billingPeriod"] = period, ["defaultPrice"] = price });
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    private Task<Guid> CreateAsync(string name, params JsonObject[] items) => CreateAsync(name, null, null, items);

    private async Task<Guid> CreateAsync(string name, string? validFrom = null, string? validTo = null, params JsonObject[] items)
    {
        JsonObject request = Package(name, items.Length == 0 ? [Item(_monthly)] : items);
        request["validFrom"] = validFrom;
        request["validTo"] = validTo;
        using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), request);
        Assert.True(response.StatusCode == HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    private async Task<JsonElement[]> ListAsync(Guid user, string query = "")
    {
        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Get, Url(_tenant) + query);
        Assert.True(response.StatusCode == HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
        return [.. (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("items").EnumerateArray()];
    }

    private async Task<string[]> NamesAsync(Guid user, string query = "") =>
        [.. (await ListAsync(user, query)).Select(p => p.GetProperty("name").GetString()!)];

    private async Task<string> RowAsync(Guid package) =>
        await _db.ScalarAsync<string>($"select concat_ws('|', name, is_active::text) from public.enrollment_packages where id = '{package}'") ?? "";

    // concept|price|promo months|quantity, "-" for empty; monthly first (it was created first, so its v7 id sorts first).
    private async Task<string> ItemsAsync(Guid package) =>
        await _db.ScalarAsync<string>($"""
            select string_agg(concat_ws('|', concept_id, coalesce(trunc(price)::text, '-'), coalesce(promo_months::text, '-'), quantity), ',' order by c.name)
            from public.package_items i join public.billing_concepts c on c.id = i.concept_id where i.package_id = '{package}'
            """) ?? "";

    private static async Task<JsonElement> AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == status, text);
        JsonElement body = JsonSerializer.Deserialize<JsonElement>(text);
        Assert.Equal(code, body.GetProperty("code").GetString());
        return body;
    }

    private static async Task AssertFieldAsync(HttpResponseMessage response, string field)
    {
        JsonElement body = await AssertProblemAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
        Assert.Contains(field, body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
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
            insert into auth.users (id, email) values ('{user}', '{user:N}@packages.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }

    private Task<long> SqlAsync(Guid user, Guid tenant, string sql) =>
        _db.ScalarAsync<long>($"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{tenant}'; {sql}", _db.AppApiConnectionString);

    private Task<long> CountAsync(string from) => _db.ScalarAsync<long>($"select count(*) from public.{from}");
}
