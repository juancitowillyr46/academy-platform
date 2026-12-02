using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace AcademyPlatform.Integration.Tests.Tenancy;

[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class TenantIsolationTests : IAsyncLifetime, IDisposable
{
    private static readonly Guid Pumas = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid Tigres = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid Halcones = Guid.Parse("20000000-0000-0000-0000-000000000003");
    private static readonly Guid Ana = Guid.Parse("10000000-0000-0000-0000-000000000001");       // owner de Los Pumas
    private static readonly Guid Elena = Guid.Parse("10000000-0000-0000-0000-000000000002");     // DISABLED en Los Pumas
    private static readonly Guid Felipe = Guid.Parse("10000000-0000-0000-0000-000000000004");    // sin academia
    private static readonly Guid Gloria = Guid.Parse("10000000-0000-0000-0000-000000000005");    // Pumas y Tigres
    private static readonly Guid Hugo = Guid.Parse("10000000-0000-0000-0000-000000000006");      // owner de Los Halcones (suspendida)
    private static readonly Guid PumasWidget = Guid.Parse("40000000-0000-0000-0000-0000000000a1");
    private static readonly Guid TigresWidget = Guid.Parse("40000000-0000-0000-0000-0000000000b1");

    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;

    public TenantIsolationTests(DatabaseFixture db)
    {
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        // Tabla solo de pruebas; la RLS permisiva es solo de esta tabla (las políticas reales llegan con HU-00.05).
        await _db.ExecuteAsync($"""
            create table if not exists public.test_widgets (id uuid primary key, tenant_id uuid not null references public.tenants (id), name text not null);
            alter table public.test_widgets enable row level security;
            do $$ begin
              if not exists (select from pg_policies where tablename = 'test_widgets') then
                create policy test_widgets_all on public.test_widgets for all to app_api using (true) with check (true);
              end if;
            end $$;
            delete from public.test_widgets;
            insert into public.test_widgets (id, tenant_id, name) values
              ('{PumasWidget}', '{Pumas}', 'Balón Pumas'),
              ('{TigresWidget}', '{Tigres}', 'Balón Tigres');
            """);
    }

    // La tabla de pruebas no debe verse desde otras pruebas que inspeccionan el esquema.
    public Task DisposeAsync() => _db.ExecuteAsync("drop table if exists public.test_widgets");

    public void Dispose() => _factory.Dispose();

    private HttpClient ClientFor(Guid userId)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(userId));
        return client;
    }

    private static Uri Url(Guid tenantId, string path = "") => new($"/api/v1/tenants/{tenantId}/test-widgets{path}", UriKind.Relative);

    private static async Task<string> CodeAsync(HttpResponseMessage response)
    {
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("code").GetString()!;
    }

    // [Int] Criterio 1: miembro ACTIVE de tenant ACTIVE continúa.
    [Fact]
    public async Task Active_member_of_active_tenant_continues()
    {
        using HttpClient client = ClientFor(Ana);
        using HttpResponseMessage response = await client.GetAsync(Url(Pumas));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // [Int] Criterio 1: no miembro, DISABLED e inexistente son indistinguibles (404 RESOURCE_NOT_FOUND).
    [Fact]
    public async Task Non_member_disabled_member_and_unknown_tenant_are_indistinguishable_404()
    {
        var cases = new (Guid User, Guid Tenant)[]
        {
            (Felipe, Pumas),            // no miembro de ninguna academia
            (Ana, Tigres),              // miembro de otra academia, no de esta
            (Elena, Pumas),             // miembro DISABLED
            (Ana, Guid.NewGuid()),      // tenant inexistente
        };
        var bodies = new List<string>();
        foreach ((Guid user, Guid tenant) in cases)
        {
            using HttpClient client = ClientFor(user);
            using HttpResponseMessage response = await client.GetAsync(Url(tenant));
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal("RESOURCE_NOT_FOUND", await CodeAsync(response));
            bodies.Add((await response.Content.ReadAsStringAsync()).Split("traceId")[0]);
        }

        Assert.Single(bodies.Distinct());
    }

    // [Int] Criterio 1: tenant SUSPENDED → 403 TENANT_SUSPENDED (a un miembro ACTIVE); a un extraño sigue siendo 404.
    [Fact]
    public async Task Suspended_tenant_returns_403_to_active_member_and_404_to_strangers()
    {
        using HttpClient hugo = ClientFor(Hugo);
        using HttpResponseMessage suspended = await hugo.GetAsync(Url(Halcones));
        Assert.Equal(HttpStatusCode.Forbidden, suspended.StatusCode);
        Assert.Equal("TENANT_SUSPENDED", await CodeAsync(suspended));

        using HttpClient ana = ClientFor(Ana);
        using HttpResponseMessage stranger = await ana.GetAsync(Url(Halcones));
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
    }

    // [Int] Criterio 2: A lista y pide por id; solo ve A y recibe 404 para B.
    [Fact]
    public async Task Member_of_A_lists_only_A_rows_and_gets_404_for_B_rows()
    {
        using HttpClient ana = ClientFor(Ana);
        var list = await ana.GetFromJsonAsync<List<WidgetResponse>>(Url(Pumas));
        Assert.Equal([PumasWidget], list!.Select(w => w.Id));

        using HttpResponseMessage own = await ana.GetAsync(Url(Pumas, $"/{PumasWidget}"));
        Assert.Equal(HttpStatusCode.OK, own.StatusCode);

        // El id de B, pedido por la ruta de A: el filtro Tenant lo oculta.
        using HttpResponseMessage other = await ana.GetAsync(Url(Pumas, $"/{TigresWidget}"));
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal("RESOURCE_NOT_FOUND", await CodeAsync(other));

        // Y por la ruta de B, a la que Ana no pertenece: 404 por B3.
        using HttpResponseMessage viaB = await ana.GetAsync(Url(Tigres, $"/{TigresWidget}"));
        Assert.Equal(HttpStatusCode.NotFound, viaB.StatusCode);
    }

    // [Int] Aislamiento (A no escribe B): modificar un registro de B desde A → 404 y B queda intacto.
    [Fact]
    public async Task Member_of_A_cannot_write_B_rows()
    {
        using HttpClient ana = ClientFor(Ana);
        using HttpResponseMessage viaA = await ana.PutAsJsonAsync(Url(Pumas, $"/{TigresWidget}"), new CreateWidgetRequest("hackeado"));
        Assert.Equal(HttpStatusCode.NotFound, viaA.StatusCode);
        using HttpResponseMessage viaB = await ana.PutAsJsonAsync(Url(Tigres, $"/{TigresWidget}"), new CreateWidgetRequest("hackeado"));
        Assert.Equal(HttpStatusCode.NotFound, viaB.StatusCode);
        using HttpResponseMessage create = await ana.PostAsJsonAsync(Url(Tigres), new CreateWidgetRequest("intruso"));
        Assert.Equal(HttpStatusCode.NotFound, create.StatusCode);

        Assert.Equal("Balón Tigres", await _db.ScalarAsync<string>($"select name from public.test_widgets where id = '{TigresWidget}'"));
        Assert.Equal(0, await _db.ScalarAsync<long>("select count(*) from public.test_widgets where name in ('hackeado', 'intruso')"));
    }

    // [Int] Criterio 3: un tenantId manipulado en el cuerpo se ignora; el registro queda en la academia de la ruta.
    [Fact]
    public async Task Create_ignores_tenantId_in_body_and_uses_the_route_tenant()
    {
        using HttpClient ana = ClientFor(Ana);
        using var body = new StringContent($$"""{"name":"Conos","tenantId":"{{Tigres}}"}""", System.Text.Encoding.UTF8, "application/json");
        using HttpResponseMessage response = await ana.PostAsync(Url(Pumas), body);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<WidgetResponse>();
        Assert.Equal(Pumas, created!.TenantId);
        Assert.Equal(Pumas, await _db.ScalarAsync<Guid>($"select tenant_id from public.test_widgets where id = '{created.Id}'"));
    }

    // [Int] Una persona de dos academias ve en cada ruta solo los datos de esa academia.
    [Fact]
    public async Task Member_of_two_tenants_sees_only_the_route_tenant_rows()
    {
        using HttpClient gloria = ClientFor(Gloria);
        var pumas = await gloria.GetFromJsonAsync<List<WidgetResponse>>(Url(Pumas));
        var tigres = await gloria.GetFromJsonAsync<List<WidgetResponse>>(Url(Tigres));
        Assert.Equal([PumasWidget], pumas!.Select(w => w.Id));
        Assert.Equal([TigresWidget], tigres!.Select(w => w.Id));
    }

    // [Int] Update/Remove de un registro de B armado a mano desde la ruta de A: el interceptor lo frena y B queda intacto.
    [Fact]
    public async Task Forged_update_and_delete_of_B_row_from_A_do_not_modify_it()
    {
        using var ana = ClientFor(Ana);
        var forged = new ForgedWidgetRequest(Tigres, "hackeado");

        using HttpResponseMessage update = await ana.PutAsJsonAsync(Url(Pumas, $"/{TigresWidget}/forged"), forged);
        Assert.Equal(HttpStatusCode.InternalServerError, update.StatusCode);

        using HttpResponseMessage removed = await ana.DeleteAsync(Url(Pumas, $"/{TigresWidget}/forged?forgedTenantId={Tigres}"));
        Assert.Equal(HttpStatusCode.InternalServerError, removed.StatusCode);

        Assert.Equal("Balón Tigres", await _db.ScalarAsync<string>($"select name from public.test_widgets where id = '{TigresWidget}'"));
    }

    // [Int] Id de B con el TenantId de A: UPDATE/DELETE llevan AND tenant_id = A, afectan 0 filas y B no se modifica ni se mueve a A.
    [Fact]
    public async Task Forged_update_and_delete_with_B_id_and_A_tenant_do_not_touch_B_and_leak_nothing()
    {
        using var ana = ClientFor(Ana);

        using HttpResponseMessage update = await ana.PutAsJsonAsync(Url(Pumas, $"/{TigresWidget}/forged"), new ForgedWidgetRequest(Pumas, "hackeado"));
        using HttpResponseMessage removed = await ana.DeleteAsync(Url(Pumas, $"/{TigresWidget}/forged?forgedTenantId={Pumas}"));

        foreach (HttpResponseMessage response in new[] { update, removed })
        {
            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            string body = await response.Content.ReadAsStringAsync();
            Assert.Equal("INTERNAL_ERROR", await CodeAsync(response));
            foreach (string leak in new[] { "UPDATE", "DELETE", "test_widgets", "tenant_id", "Concurrency", "Exception", "   at " })
            {
                Assert.DoesNotContain(leak, body, StringComparison.OrdinalIgnoreCase);
            }
        }

        Assert.Equal("Balón Tigres", await _db.ScalarAsync<string>($"select name from public.test_widgets where id = '{TigresWidget}'"));
        Assert.Equal(Tigres, await _db.ScalarAsync<Guid>($"select tenant_id from public.test_widgets where id = '{TigresWidget}'"));
    }
}
