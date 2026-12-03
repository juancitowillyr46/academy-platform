using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.Tenancy;

/// <summary>HU-01.07: reading and saving the legal profile, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class LegalProfileTests : IAsyncLifetime, IDisposable
{
    private const string Columns = "(tenant_id, legal_name, tax_id_type, tax_id, tax_regime, address, city_code, email";

    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _owner;

    public LegalProfileTests(DatabaseFixture db)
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
    [Fact]
    public async Task Owner_saves_and_replaces_the_legal_profile()
    {
        using HttpResponseMessage created = await SaveAsync(_owner, _tenant, Body(b => b["legalName"] = "  Club Uno  "));
        using HttpResponseMessage replaced = await SaveAsync(_owner, _tenant, Body(b =>
        {
            b["legalName"] = "Ana Ramírez";
            b["taxIdType"] = "CC";
            b["taxId"] = "10203040";
            b["taxIdDv"] = null;
            b["taxRegime"] = "SIMPLE_REGIME";
            b["phone"] = null;
        }));
        using HttpResponseMessage read = await GetAsync(_owner, _tenant);

        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        JsonElement first = await created.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(
            ["address", "cityCode", "dpaAcceptedAt", "dpaAcceptedVersion", "email", "legalName", "phone", "taxId", "taxIdDv", "taxIdType", "taxRegime"],
            first.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal("Club Uno", first.GetProperty("legalName").GetString());
        Assert.Equal("NIT", first.GetProperty("taxIdType").GetString());
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        JsonElement last = await read.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Ana Ramírez", last.GetProperty("legalName").GetString());
        Assert.Equal("CC", last.GetProperty("taxIdType").GetString());
        Assert.Equal("10203040", last.GetProperty("taxId").GetString());
        Assert.Equal(JsonValueKind.Null, last.GetProperty("taxIdDv").ValueKind);
        Assert.Equal("SIMPLE_REGIME", last.GetProperty("taxRegime").GetString());
        Assert.Equal(JsonValueKind.Null, last.GetProperty("phone").ValueKind);
        Assert.Equal("66001", last.GetProperty("cityCode").GetString());
        Assert.Equal(1, await CountAsync($"tenant_legal_profiles where tenant_id = '{_tenant}'"));
    }

    // Criterion 2.
    [Theory]
    [InlineData("legalName")]
    [InlineData("taxIdType")]
    [InlineData("taxId")]
    [InlineData("taxRegime")]
    [InlineData("address")]
    [InlineData("cityCode")]
    [InlineData("email")]
    public async Task Required_fields(string field)
    {
        using HttpResponseMessage response = await SaveAsync(_owner, _tenant, Body(b => b.Remove(field)));

        await AssertInvalidAsync(response, field);
    }

    // Criterion 8.
    [Theory]
    [InlineData("taxIdDv", null)]
    [InlineData("taxIdDv", "3")]
    [InlineData("taxIdDv", "22")]
    [InlineData("taxId", "12a45")]
    [InlineData("taxId", "12345678901")]
    [InlineData("cityCode", "6600")]
    [InlineData("cityCode", "6600a")]
    [InlineData("email", "correo")]
    [InlineData("email", "a@b.test\n")]
    [InlineData("phone", "3101234567")]
    [InlineData("legalName", "Club\u0000")]
    [InlineData("address", "Cra 1\nX")]
    public async Task Invalid_formats(string field, string? value)
    {
        using HttpResponseMessage response = await SaveAsync(_owner, _tenant, Body(b => b[field] = value));

        await AssertInvalidAsync(response, field);
    }

    // Criterion 8.
    [Fact]
    public async Task A_citizen_id_has_no_check_digit()
    {
        using HttpResponseMessage response = await SaveAsync(_owner, _tenant, Body(b => b["taxIdType"] = "CC"));

        await AssertInvalidAsync(response, "taxIdDv");
    }

    // Criterion 3.
    [Fact]
    public async Task Saving_keeps_the_signed_agreement_and_the_invoicing_data()
    {
        (await SaveAsync(_owner, _tenant, Body())).EnsureSuccessStatusCode();
        await _db.ExecuteAsync($"""
            update public.tenant_legal_profiles set dpa_accepted_version = '2026-11', dpa_accepted_at = '2026-11-15T15:00:00Z',
              data_policy_version = '1.0', invoicing_provider = 'FACTUS', invoicing_credentials_ref = 'vault:x' where tenant_id = '{_tenant}'
            """);

        using HttpResponseMessage response = await SaveAsync(_owner, _tenant, Body(b =>
        {
            b["legalName"] = "Otro";
            b["dpaAcceptedVersion"] = "9999";
            b["dpaAcceptedAt"] = "2030-01-01T00:00:00Z";
        }));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        string text = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("vault", text, StringComparison.Ordinal);
        var body = JsonElement.Parse(text);
        Assert.Equal("2026-11", body.GetProperty("dpaAcceptedVersion").GetString());
        Assert.Equal(DateTimeOffset.Parse("2026-11-15T15:00:00Z", System.Globalization.CultureInfo.InvariantCulture), body.GetProperty("dpaAcceptedAt").GetDateTimeOffset());
        Assert.Equal(1, await CountAsync($"tenant_legal_profiles where tenant_id = '{_tenant}' and legal_name = 'Otro' and dpa_accepted_version = '2026-11' and data_policy_version = '1.0' and invoicing_provider = 'FACTUS' and invoicing_credentials_ref = 'vault:x'"));
    }

    // Criterion 3.
    [Theory]
    [InlineData("dpa_accepted_version", "'9999'")]
    [InlineData("dpa_accepted_at", "now()")]
    public async Task The_database_rejects_the_signed_agreement_from_the_api(string column, string value)
    {
        PostgresException insert = await Assert.ThrowsAsync<PostgresException>(() => InsertAsync(_owner, $", {column}", $", {value}"));
        (await SaveAsync(_owner, _tenant, Body())).EnsureSuccessStatusCode();
        PostgresException update = await Assert.ThrowsAsync<PostgresException>(() => UpdateAsync(_owner, $"{column} = {value}"));

        Assert.Equal("AP003", insert.SqlState);
        Assert.Equal("AP003", update.SqlState);
        Assert.Equal(1, await UpdateAsync(_owner, "legal_name = 'Permitido'"));
    }

    // Criteria 4 and 5.
    [Theory]
    [InlineData("OWNER", true)]
    [InlineData("ADMIN", true)]
    [InlineData("STAFF", false)]
    [InlineData("VIEWER", false)]
    public async Task Only_owner_and_admin_read(string role, bool allowed)
    {
        (await SaveAsync(_owner, _tenant, Body())).EnsureSuccessStatusCode();
        Guid reader = await CreateMemberAsync(_tenant, role);

        using HttpResponseMessage response = await GetAsync(reader, _tenant);

        Assert.Equal(allowed ? 1 : 0, await SqlAsync(reader, "select count(*) from public.tenant_legal_profiles"));
        if (allowed)
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
        else
        {
            await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        }
    }

    // Criterion 5.
    [Theory]
    [InlineData("ADMIN")]
    [InlineData("STAFF")]
    [InlineData("VIEWER")]
    public async Task Only_owner_saves(string role)
    {
        Guid other = await CreateMemberAsync(_tenant, role);

        using HttpResponseMessage create = await SaveAsync(other, _tenant, Body());
        PostgresException insert = await Assert.ThrowsAsync<PostgresException>(() => InsertAsync(other));
        (await SaveAsync(_owner, _tenant, Body())).EnsureSuccessStatusCode();
        using HttpResponseMessage change = await SaveAsync(other, _tenant, Body(b => b["legalName"] = "Otro"));

        await AssertProblemAsync(create, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        Assert.Equal("42501", insert.SqlState);
        await AssertProblemAsync(change, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        Assert.Equal(0, await UpdateAsync(other, "legal_name = 'Otro'"));
        Assert.Equal(1, await CountAsync($"tenant_legal_profiles where tenant_id = '{_tenant}' and legal_name = 'Club Uno'"));
    }

    // Criterion 6.
    [Fact]
    public async Task Without_data_it_is_not_found()
    {
        using HttpResponseMessage response = await GetAsync(_owner, _tenant);

        await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
    }

    // Criterion 7: A cannot read or write B.
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid ownerB = await CreateMemberAsync(tenantB, "OWNER");
        (await SaveAsync(ownerB, tenantB, Body(b => b["legalName"] = "Club B"))).EnsureSuccessStatusCode();

        using HttpResponseMessage read = await GetAsync(_owner, tenantB);
        using HttpResponseMessage save = await SaveAsync(_owner, tenantB, Body());
        using HttpResponseMessage own = await GetAsync(_owner, _tenant);

        await AssertProblemAsync(read, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        await AssertProblemAsync(save, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        await AssertProblemAsync(own, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        Assert.Equal(0, await SqlAsync(_owner, "select count(*) from public.tenant_legal_profiles", tenantB));
        Assert.Equal(1, await CountAsync($"tenant_legal_profiles where tenant_id = '{tenantB}' and legal_name = 'Club B'"));
    }

    // Contract: 401.
    [Fact]
    public async Task A_session_is_required()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage read = await client.GetAsync(Url(_tenant));
        using HttpResponseMessage save = await client.PutAsJsonAsync(Url(_tenant), Body());

        await AssertProblemAsync(read, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
        await AssertProblemAsync(save, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
    }

    // Criterion 9.
    [Fact]
    public async Task Saves_are_audited_once()
    {
        (await SaveAsync(_owner, _tenant, Body())).EnsureSuccessStatusCode();
        (await SaveAsync(_owner, _tenant, Body(b => b["legalName"] = "Club Dos"))).EnsureSuccessStatusCode();
        (await SaveAsync(_owner, _tenant, Body(b => b["legalName"] = "Club Dos"))).EnsureSuccessStatusCode();

        string logs = $"audit_logs where tenant_id = '{_tenant}'";
        Assert.Equal(2, await CountAsync(logs));
        Assert.Equal(1, await CountAsync($"{logs} and action = 'CREATE' and user_id = '{_owner}'"));
        Assert.Equal(1, await CountAsync($"{logs} and action = 'UPDATE' and user_id = '{_owner}' and changes->'before'->>'legal_name' = 'Club Uno' and changes->'after'->>'legal_name' = 'Club Dos'"));
    }

    // Criterion 10: an open transaction holds the academy row, which the foreign key needs, until both requests are waiting.
    [Fact]
    public async Task Two_first_saves_at_once_keep_one_row()
    {
        Guid other = await CreateMemberAsync(_tenant, "OWNER");

        HttpResponseMessage[] responses = await AtOnceAsync(
            $"select 1 from public.tenants where id = '{_tenant}' for update",
            () => SaveAsync(_owner, _tenant, Body()),
            () => SaveAsync(other, _tenant, Body(b => b["legalName"] = "Club Dos")));

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.Equal(1, await CountAsync($"tenant_legal_profiles where tenant_id = '{_tenant}'"));
        Assert.Equal(1, await CountAsync($"audit_logs where tenant_id = '{_tenant}' and action = 'CREATE'"));
        Assert.Equal(1, await CountAsync($"audit_logs where tenant_id = '{_tenant}' and action = 'UPDATE'"));
    }

    // Criterion 10.
    [Fact]
    public async Task Two_changes_at_once_do_not_mix()
    {
        Guid other = await CreateMemberAsync(_tenant, "OWNER");
        (await SaveAsync(_owner, _tenant, Body())).EnsureSuccessStatusCode();

        HttpResponseMessage[] responses = await AtOnceAsync(
            $"select 1 from public.tenant_legal_profiles where tenant_id = '{_tenant}' for update",
            () => SaveAsync(_owner, _tenant, Body(b => b["legalName"] = "Club Dos")),
            () => SaveAsync(other, _tenant, Body(b => b["address"] = "Cl 9")));

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.Equal(1, await CountAsync($"tenant_legal_profiles where tenant_id = '{_tenant}' and ((legal_name = 'Club Dos' and address = 'Cra 1 # 2-3') or (legal_name = 'Club Uno' and address = 'Cl 9'))"));
        Assert.Equal(2, await CountAsync($"audit_logs where tenant_id = '{_tenant}' and action = 'UPDATE'"));
    }

    private static string Url(Guid tenant) => $"/api/v1/tenants/{tenant}/legal-profile";

    private static JsonObject Body(Action<JsonObject>? change = null)
    {
        var body = new JsonObject
        {
            ["legalName"] = "Club Uno",
            ["taxIdType"] = "NIT",
            ["taxId"] = "900000001",
            ["taxIdDv"] = "2",
            ["taxRegime"] = "NOT_VAT_RESPONSIBLE",
            ["address"] = "Cra 1 # 2-3",
            ["cityCode"] = "66001",
            ["phone"] = "+573101234567",
            ["email"] = "facturacion@club.test",
        };
        change?.Invoke(body);
        return body;
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private async Task AssertInvalidAsync(HttpResponseMessage response, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
        Assert.Contains(field, body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
        Assert.Equal(0, await CountAsync($"tenant_legal_profiles where tenant_id = '{_tenant}'"));
    }

    private HttpClient Client(Guid user)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return client;
    }

    private Task<HttpResponseMessage> GetAsync(Guid user, Guid tenant) => Client(user).GetAsync(Url(tenant));

    private Task<HttpResponseMessage> SaveAsync(Guid user, Guid tenant, JsonObject body) => Client(user).PutAsJsonAsync(Url(tenant), body);

    private async Task<HttpResponseMessage[]> AtOnceAsync(string lockSql, params Func<Task<HttpResponseMessage>>[] requests)
    {
        await using var connection = new NpgsqlConnection(_db.AdminConnectionString);
        await connection.OpenAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();
        await using (var lockRow = new NpgsqlCommand(lockSql, connection, transaction))
        {
            await lockRow.ExecuteNonQueryAsync();
        }

        Task<HttpResponseMessage>[] running = [.. requests.Select(r => r())];
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (await _db.ScalarAsync<long>("select count(*) from pg_stat_activity where wait_event_type = 'Lock' and (query like '%tenant_legal_profiles%' or query like '%audit_logs%') and pid <> pg_backend_pid()") < requests.Length)
        {
            await Task.Delay(50, timeout.Token);
        }

        await transaction.CommitAsync();
        return await Task.WhenAll(running);
    }

    private Task<long> SqlAsync(Guid user, string sql, Guid? tenant = null) =>
        _db.ScalarAsync<long>($"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{tenant ?? _tenant}'; {sql}", _db.AppApiConnectionString);

    private Task<long> InsertAsync(Guid user, string column = "", string value = "") =>
        SqlAsync(user, $"with i as (insert into public.tenant_legal_profiles {Columns}{column}) values ('{_tenant}', 'X', 'CC', '12345', 'SIMPLE_REGIME', 'X', '66001', 'x@x.test'{value}) returning 1) select count(*) from i");

    private Task<long> UpdateAsync(Guid user, string change) =>
        SqlAsync(user, $"with u as (update public.tenant_legal_profiles set {change} returning 1) select count(*) from u");

    private Task<long> CountAsync(string from) => _db.ScalarAsync<long>($"select count(*) from public.{from}");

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
            insert into auth.users (id, email) values ('{user}', '{user:N}@legal.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }
}
