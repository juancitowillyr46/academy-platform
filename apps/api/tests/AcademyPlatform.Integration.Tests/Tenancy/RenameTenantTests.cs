using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.Tenancy;

/// <summary>HU-01.10: reading the academy and renaming it, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class RenameTenantTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _owner;

    public RenameTenantTests(DatabaseFixture db)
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

    // Criterion 1: also when the academy has a brand without its own visible name.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Owner_renames_and_my_academies_show_the_new_name(bool withBrand)
    {
        if (withBrand)
        {
            await _db.ExecuteAsync($"insert into public.tenant_branding (tenant_id, primary_color) values ('{_tenant}', '#1E6B45')");
        }

        using HttpResponseMessage response = await RenameAsync(_owner, _tenant, "  Club Nuevo  ");
        using HttpResponseMessage mine = await Client(_owner).GetAsync("/api/v1/me/tenants");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(["id", "name"], body.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(_tenant.ToString(), body.GetProperty("id").GetString());
        Assert.Equal("Club Nuevo", body.GetProperty("name").GetString());
        JsonElement academy = (await mine.Content.ReadFromJsonAsync<JsonElement>()).EnumerateArray().Single();
        Assert.Equal("Club Nuevo", academy.GetProperty("name").GetString());
        Assert.Equal("Club Nuevo", academy.GetProperty("branding").GetProperty("displayName").GetString());
    }

    // Criterion 2 and HU-00.13 criterion 5: the API answers 400 with the field.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Los\0Pumas")]
    [InlineData(null)]
    public async Task An_invalid_name_is_rejected(string? name)
    {
        using HttpResponseMessage response = await RenameAsync(_owner, _tenant, name);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
        Assert.Contains("name", body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
        Assert.Equal("Club", await NameAsync(_tenant));
    }

    // Criterion 3: the API and the database.
    [Theory]
    [InlineData("ADMIN")]
    [InlineData("STAFF")]
    [InlineData("VIEWER")]
    public async Task Only_the_owner_renames(string role)
    {
        Guid other = await CreateMemberAsync(_tenant, role);

        using HttpResponseMessage response = await RenameAsync(other, _tenant, "Otro");

        await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        Assert.Equal(0, await SqlAsync(other, "with u as (update public.tenants set name = 'Otro' returning 1) select count(*) from u"));
        Assert.Equal("Club", await NameAsync(_tenant));
    }

    // Criterion 4 and criterion 9's isolation: A cannot read or write B.
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        await CreateMemberAsync(tenantB, "OWNER");

        using HttpResponseMessage rename = await RenameAsync(_owner, tenantB, "Otro");
        using HttpResponseMessage read = await Client(_owner).GetAsync(Url(tenantB));

        await AssertProblemAsync(rename, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        await AssertProblemAsync(read, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        Assert.Equal(0, await SqlAsync(_owner, "with u as (update public.tenants set name = 'Otro' returning 1) select count(*) from u", tenantB));
        Assert.Equal("Club", await NameAsync(tenantB));
    }

    // Criterion 5.
    [Fact]
    public async Task A_suspended_academy_is_not_renamed()
    {
        await _db.ExecuteAsync($"update public.tenants set status = 'SUSPENDED' where id = '{_tenant}'");

        using HttpResponseMessage response = await RenameAsync(_owner, _tenant, "Otro");

        await AssertProblemAsync(response, HttpStatusCode.Forbidden, "TENANT_SUSPENDED");
        Assert.Equal("Club", await NameAsync(_tenant));
    }

    // Criterion 6: column privileges, even for the owner's session.
    [Theory]
    [InlineData("slug = 'otro'")]
    [InlineData("status = 'SUSPENDED'")]
    [InlineData("suspended_reason = 'x'")]
    [InlineData("business_type = 'ACADEMY'")]
    [InlineData("timezone = 'UTC'")]
    [InlineData("currency = 'USD'")]
    [InlineData("settings = '{}'")]
    public async Task The_api_cannot_change_other_columns(string change)
    {
        PostgresException error = await Assert.ThrowsAsync<PostgresException>(() =>
            SqlAsync(_owner, $"with u as (update public.tenants set {change} returning 1) select count(*) from u"));

        Assert.Equal("42501", error.SqlState);
        Assert.Equal(1, await CountAsync($"tenants where id = '{_tenant}' and slug = 't-{_tenant:N}' and status = 'ACTIVE' and timezone = 'America/Bogota'"));
    }

    // Criterion 6: the owner's session can change the name itself.
    [Fact]
    public async Task The_owner_session_can_change_the_name_column()
    {
        Assert.Equal(1, await SqlAsync(_owner, "with u as (update public.tenants set name = 'Otro', updated_at = now() returning 1) select count(*) from u"));
    }

    // Criterion 7.
    [Fact]
    public async Task Renaming_is_audited_once()
    {
        (await RenameAsync(_owner, _tenant, "Club Dos")).EnsureSuccessStatusCode();
        using HttpResponseMessage same = await RenameAsync(_owner, _tenant, " Club Dos ");

        Assert.Equal(HttpStatusCode.OK, same.StatusCode);
        string logs = $"audit_logs where tenant_id = '{_tenant}' and entity = 'tenants'";
        Assert.Equal(1, await CountAsync(logs));
        Assert.Equal(1, await CountAsync(
            $"{logs} and action = 'UPDATE' and entity_id = '{_tenant}' and user_id = '{_owner}' and changes->'before'->>'name' = 'Club' and changes->'after'->>'name' = 'Club Dos'"));
    }

    // Criterion 9.
    [Theory]
    [InlineData("OWNER", true)]
    [InlineData("ADMIN", true)]
    [InlineData("STAFF", false)]
    [InlineData("VIEWER", false)]
    public async Task Owner_and_admin_read_the_academy(string role, bool allowed)
    {
        Guid reader = role == "OWNER" ? _owner : await CreateMemberAsync(_tenant, role);

        using HttpResponseMessage response = await Client(reader).GetAsync(Url(_tenant));

        if (!allowed)
        {
            await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
            return;
        }

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(["currency", "id", "name", "slug", "timezone"], body.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(_tenant.ToString(), body.GetProperty("id").GetString());
        Assert.Equal("Club", body.GetProperty("name").GetString());
        Assert.Equal($"t-{_tenant:N}", body.GetProperty("slug").GetString());
        Assert.Equal("America/Bogota", body.GetProperty("timezone").GetString());
        Assert.Equal("COP", body.GetProperty("currency").GetString());
    }

    // Contract: 401.
    [Fact]
    public async Task A_session_is_required()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage read = await client.GetAsync(Url(_tenant));
        using HttpResponseMessage rename = await client.PatchAsJsonAsync(Url(_tenant), new { name = "Otro" });

        await AssertProblemAsync(read, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
        await AssertProblemAsync(rename, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
    }

    private static string Url(Guid tenant) => $"/api/v1/tenants/{tenant}";

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private HttpClient Client(Guid user)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return client;
    }

    private Task<HttpResponseMessage> RenameAsync(Guid user, Guid tenant, string? name) => Client(user).PatchAsJsonAsync(Url(tenant), new { name });

    private Task<long> SqlAsync(Guid user, string sql, Guid? tenant = null) =>
        _db.ScalarAsync<long>($"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{tenant ?? _tenant}'; {sql}", _db.AppApiConnectionString);

    private Task<long> CountAsync(string from) => _db.ScalarAsync<long>($"select count(*) from public.{from}");

    private async Task<string?> NameAsync(Guid tenant) => await _db.ScalarAsync<string>($"select name from public.tenants where id = '{tenant}'");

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
            insert into auth.users (id, email) values ('{user}', '{user:N}@rename.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }
}
