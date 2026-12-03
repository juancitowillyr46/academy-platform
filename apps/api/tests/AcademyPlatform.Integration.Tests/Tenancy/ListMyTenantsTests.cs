using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.Tenancy;

/// <summary>HU-01.02: academies of the session user, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class ListMyTenantsTests(DatabaseFixture db)
{
    private const string Url = "/api/v1/me/tenants";
    private const string Signature = "public.list_my_tenants()";

    // Criterion 1.
    [Fact]
    public async Task User_gets_every_academy_with_its_role()
    {
        Guid user = await CreateUserAsync();
        Guid first = await CreateTenantAsync("Alfa");
        Guid second = await CreateTenantAsync("Beta");
        await AddMemberAsync(first, user, "ADMIN");
        await AddMemberAsync(second, user, "OWNER");

        JsonElement[] items = await ListAsync(user);

        Assert.Equal([first, second], items.Select(i => i.GetProperty("tenantId").GetGuid()));
        Assert.Equal(["ADMIN", "OWNER"], items.Select(i => i.GetProperty("role").GetString()));
        Assert.Equal(["Alfa", "Beta"], items.Select(i => i.GetProperty("name").GetString()));
        Assert.All(items, i => Assert.StartsWith("t-", i.GetProperty("slug").GetString(), StringComparison.Ordinal));
    }

    // Criterion 2.
    [Fact]
    public async Task Disabled_membership_and_suspended_academy_are_hidden()
    {
        Guid user = await CreateUserAsync();
        Guid visible = await CreateTenantAsync("Visible");
        await AddMemberAsync(visible, user, "STAFF");
        await AddMemberAsync(await CreateTenantAsync("Deshabilitado"), user, "STAFF", "DISABLED");
        await AddMemberAsync(await CreateTenantAsync("Suspendida", "SUSPENDED"), user, "OWNER");

        JsonElement[] items = await ListAsync(user);

        Assert.Equal(visible, Assert.Single(items).GetProperty("tenantId").GetGuid());
    }

    // Criterion 3.
    [Fact]
    public async Task User_without_memberships_gets_an_empty_list() =>
        Assert.Empty(await ListAsync(await CreateUserAsync()));

    // Criterion 4.
    [Fact]
    public async Task Academy_without_branding_uses_its_name_and_the_list_is_sorted()
    {
        Guid user = await CreateUserAsync();
        Guid branded = await CreateTenantAsync("Aaa");
        Guid plain = await CreateTenantAsync("Mmm");
        await AddMemberAsync(branded, user, "OWNER");
        await AddMemberAsync(plain, user, "OWNER");
        await db.ExecuteAsync($"insert into public.tenant_branding (tenant_id, display_name, logo_path, primary_color) values ('{branded}', 'Zzz', 'branding/logo.png', '#0B5D1E')");

        JsonElement[] items = await ListAsync(user);

        Assert.Equal([plain, branded], items.Select(i => i.GetProperty("tenantId").GetGuid()));
        JsonElement[] branding = [.. items.Select(i => i.GetProperty("branding"))];
        Assert.Equal(["Mmm", "Zzz"], branding.Select(b => b.GetProperty("displayName").GetString()));
        Assert.Equal([null, "#0B5D1E"], branding.Select(b => b.GetProperty("primaryColor").GetString()));
        Assert.All(branding, b => Assert.Equal(JsonValueKind.Null, b.GetProperty("logoUrl").ValueKind));
    }

    // Criterion 5.
    [Fact]
    public async Task Each_user_gets_only_their_academies()
    {
        Guid userA = await CreateUserAsync();
        Guid userB = await CreateUserAsync();
        Guid tenantA = await CreateTenantAsync("A");
        Guid tenantB = await CreateTenantAsync("B");
        await AddMemberAsync(tenantA, userA, "OWNER");
        await AddMemberAsync(tenantB, userB, "OWNER");

        Assert.Equal(tenantA, Assert.Single(await ListAsync(userA)).GetProperty("tenantId").GetGuid());
        Assert.Equal(tenantB, Assert.Single(await ListAsync(userB)).GetProperty("tenantId").GetGuid());
    }

    // Criterion 5.
    [Fact]
    public async Task Missing_session_is_rejected()
    {
        await using var factory = new TenantApiFactory(db.AppApiConnectionString);
        using HttpClient client = factory.CreateClient();
        using HttpResponseMessage response = await client.GetAsync(Url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("UNAUTHENTICATED", (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    // Criterion 5.
    [Fact]
    public async Task Database_returns_nothing_without_a_user() =>
        Assert.Equal(0, await db.ScalarAsync<long>("select count(*) from public.list_my_tenants()", db.AppApiConnectionString));

    // Criterion 5: it cannot be executed even by switching roles.
    [Fact]
    public async Task App_api_acting_as_authenticated_is_rejected()
    {
        PostgresException error = await Assert.ThrowsAsync<PostgresException>(() =>
            db.ScalarAsync<long>("set role authenticated; select count(*) from public.list_my_tenants()", db.AppApiConnectionString));
        Assert.Equal("42501", error.SqlState);
    }

    // Criterion 5.
    [Theory]
    [InlineData("app_api", true)]
    [InlineData("anon", false)]
    [InlineData("authenticated", false)]
    [InlineData("service_role", false)]
    public async Task Only_app_api_can_execute_the_function(string role, bool allowed) =>
        Assert.Equal(allowed, await db.ScalarAsync<bool>($"select has_function_privilege('{role}', '{Signature}', 'execute')"));

    private async Task<JsonElement[]> ListAsync(Guid user)
    {
        await using var factory = new TenantApiFactory(db.AppApiConnectionString);
        using HttpClient client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        using HttpResponseMessage response = await client.GetAsync(Url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement[]>())!;
    }

    private async Task<Guid> CreateUserAsync()
    {
        var id = Guid.CreateVersion7();
        await db.ExecuteAsync($"insert into auth.users (id, email) values ('{id}', '{id:N}@owner.test')");
        return id;
    }

    private async Task<Guid> CreateTenantAsync(string name, string status = "ACTIVE")
    {
        var id = Guid.CreateVersion7();
        await db.ExecuteAsync($"insert into public.tenants (id, name, slug, business_type, status) values ('{id}', '{name}', 't-{id:N}', 'ACADEMY', '{status}')");
        return id;
    }

    private Task AddMemberAsync(Guid tenant, Guid user, string role, string status = "ACTIVE") =>
        db.ExecuteAsync($"insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', '{status}')");
}
