using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.Tenancy;

/// <summary>HU-01.01: alta de una academia por el administrador de plataforma, por la API y directamente en la base como <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class CreateTenantTests(DatabaseFixture db)
{
    private const string Url = "/api/v1/platform/tenants";
    private const string FunctionSignature = "public.create_platform_tenant(uuid, uuid, text, text, text, text, text, text)";
    private const string InnerSignature = "public.create_tenant(uuid, uuid, text, text, text, text, text, text)";

    private static readonly Guid Pumas = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid Tigres = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid Ana = Guid.Parse("10000000-0000-0000-0000-000000000001");      // OWNER Pumas, no administra la plataforma
    private static readonly Guid Gloria = Guid.Parse("10000000-0000-0000-0000-000000000005");   // ADMIN Pumas
    private static readonly Guid Admin = Guid.Parse("10000000-0000-0000-0000-000000000010");    // administrador de plataforma, sin academias

    // Criterio 1.
    [Fact]
    public async Task Existing_confirmed_owner_becomes_member()
    {
        (Guid owner, string email) = await CreateUserAsync(confirmed: true);
        string slug = NewSlug();

        using HttpResponseMessage response = await PostAsync(Admin, new { name = "Club Uno", slug, businessType = "ACADEMY", ownerEmail = email.ToUpperInvariant() });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Guid id = body.GetProperty("id").GetGuid();
        Assert.Equal($"{Url}/{id}", response.Headers.Location?.ToString());
        Assert.Equal(slug, body.GetProperty("slug").GetString());
        Assert.Equal("ACADEMY", body.GetProperty("businessType").GetString());
        Assert.Equal("ACTIVE", body.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("ownerInvitationId").ValueKind);
        Guid member = body.GetProperty("ownerMemberId").GetGuid();
        Assert.Equal(1, await CountAsync($"tenants where id = '{id}' and slug = '{slug}' and status = 'ACTIVE' and created_by = '{Admin}'"));
        Assert.Equal(1, await CountAsync($"tenant_members where id = '{member}' and tenant_id = '{id}' and user_id = '{owner}' and role = 'OWNER' and status = 'ACTIVE'"));
        Assert.Equal(0, await CountAsync($"tenant_invitations where tenant_id = '{id}'"));
    }

    // Criterio 2.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Missing_or_unconfirmed_owner_gets_an_invitation(bool hasUnconfirmedAccount)
    {
        string email = hasUnconfirmedAccount ? (await CreateUserAsync(confirmed: false)).Email : $"{Guid.NewGuid():N}@owner.test";

        using HttpResponseMessage response = await PostAsync(Admin, new { name = "Club Dos", slug = NewSlug(), businessType = "GYM", ownerEmail = email });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Guid id = body.GetProperty("id").GetGuid();
        Assert.Equal(JsonValueKind.Null, body.GetProperty("ownerMemberId").ValueKind);
        Guid invitation = body.GetProperty("ownerInvitationId").GetGuid();
        Assert.Equal(1, await CountAsync($"tenant_invitations where id = '{invitation}' and tenant_id = '{id}' and email = '{email}' and role = 'OWNER' and invited_by = '{Admin}' and token_hash ~ '^[0-9a-f]{{64}}$' and expires_at between now() + interval '6 days 23 hours' and now() + interval '7 days'"));
        Assert.Equal(0, await CountAsync($"tenant_members where tenant_id = '{id}'"));
    }

    // Criterio 3.
    [Theory]
    [InlineData("admin", HttpStatusCode.BadRequest, "VALIDATION_ERROR")]
    [InlineData("platform", HttpStatusCode.BadRequest, "VALIDATION_ERROR")]
    [InlineData("Mala Forma", HttpStatusCode.BadRequest, "VALIDATION_ERROR")]
    [InlineData("", HttpStatusCode.BadRequest, "VALIDATION_ERROR")]
    [InlineData("los-pumas", HttpStatusCode.Conflict, "SLUG_TAKEN")]
    public async Task Reserved_invalid_or_taken_slug_creates_nothing(string slug, HttpStatusCode status, string code)
    {
        long before = await CountAllAsync();

        using HttpResponseMessage response = await PostAsync(Admin, new { name = "Club Tres", slug, businessType = "ACADEMY", ownerEmail = "ana.owner@test.com" });

        await AssertProblemAsync(response, status, code);
        Assert.Equal(before, await CountAllAsync());
    }

    [Fact]
    public async Task Name_without_letters_or_numbers_is_rejected()
    {
        using HttpResponseMessage response = await PostAsync(Admin, new { name = "!!!", businessType = "ACADEMY", ownerEmail = "ana.owner@test.com" });

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
    }

    // Criterio 4: el permiso se comprueba antes que los datos.
    [Theory]
    [InlineData(true, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE")]
    [InlineData(false, HttpStatusCode.Unauthorized, "UNAUTHENTICATED")]
    public async Task Only_platform_admins_can_create(bool authenticated, HttpStatusCode status, string code)
    {
        long before = await CountAllAsync();

        using HttpResponseMessage valid = await PostAsync(authenticated ? Ana : null, new { name = "Club", slug = NewSlug(), businessType = "ACADEMY", ownerEmail = "ana.owner@test.com" });
        using HttpResponseMessage invalid = await PostAsync(authenticated ? Ana : null, new { name = 5 });

        await AssertProblemAsync(valid, status, code);
        await AssertProblemAsync(invalid, status, code);
        Assert.Equal(before, await CountAllAsync());
    }

    // Criterio 6.
    [Theory]
    [InlineData(true, "tenant_members")]
    [InlineData(false, "tenant_invitations")]
    public async Task Creation_is_audited_with_the_admin_as_author(bool confirmed, string ownerTable)
    {
        string email = confirmed ? (await CreateUserAsync(confirmed: true)).Email : $"{Guid.NewGuid():N}@owner.test";
        using HttpResponseMessage response = await PostAsync(Admin, new { name = "Club Auditado", slug = NewSlug(), businessType = "ACADEMY", ownerEmail = email });
        Guid id = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        string entities = await db.ScalarAsync<string>($"select string_agg(entity, ',' order by entity) from audit_logs where tenant_id = '{id}' and user_id = '{Admin}' and actor_type = 'USER' and action = 'CREATE' and changes ->> 'before' is null and changes -> 'after' ->> 'id' = entity_id::text") ?? "";

        Assert.Equal(string.Join(',', new[] { ownerTable, "tenants" }.Order(StringComparer.Ordinal)), entities);
        Assert.Equal(2, await CountAsync($"audit_logs where tenant_id = '{id}'"));
        if (!confirmed)
        {
            Assert.Equal("[REDACTED]", await db.ScalarAsync<string>($"select changes -> 'after' ->> 'token_hash' from audit_logs where tenant_id = '{id}' and entity = 'tenant_invitations'"));
        }
    }

    // Criterio 7: crear academias no da acceso a sus datos.
    [Fact]
    public async Task Platform_admin_cannot_reach_any_academy()
    {
        using HttpResponseMessage created = await PostAsync(Admin, new { name = "Club Ajeno", slug = NewSlug(), businessType = "ACADEMY", ownerEmail = "ana.owner@test.com" });
        Guid own = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        await using var factory = new TenantApiFactory(db.AppApiConnectionString);
        using HttpClient client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(Admin));
        foreach (Guid tenant in new[] { Pumas, Tigres, own })
        {
            using HttpResponseMessage read = await client.GetAsync(new Uri($"/api/v1/tenants/{tenant}/test-items", UriKind.Relative));
            using HttpResponseMessage write = await client.PostAsJsonAsync(new Uri($"/api/v1/tenants/{tenant}/test-items", UriKind.Relative), new { name = "x" });
            Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, write.StatusCode);

            foreach (string table in new[] { "tenants", "tenant_members", "tenant_invitations", "audit_logs" })
            {
                Assert.Equal(0L, await AsAppApiAsync(Admin, tenant, $"select count(*) from public.{table}"));
            }

            await AssertDeniedAsync(Admin, tenant, $"insert into public.tenant_members (id, tenant_id, user_id, role, status) values (gen_random_uuid(), '{tenant}', '{Admin}', 'OWNER', 'ACTIVE')");
            await AssertDeniedAsync(Admin, tenant, $"insert into public.tenant_invitations (id, tenant_id, email, role, token_hash, expires_at) values (gen_random_uuid(), '{tenant}', 'x@owner.test', 'STAFF', '{Guid.NewGuid():N}', now())");
            Assert.Equal(0L, await AsAppApiAsync(Admin, tenant, "with u as (update public.tenant_members set status = status returning 1) select count(*) from u"));
        }
    }

    // Criterio 7: nadie más crea academias, tampoco por SQL.
    [Fact]
    public async Task Database_rejects_creation_by_non_admins()
    {
        long before = await CountAllAsync();
        Assert.Equal("NOT_PLATFORM_ADMIN", await AsAppApiAsync(Ana, null, Call("create_platform_tenant")));
        Assert.Equal("NOT_PLATFORM_ADMIN", await AsAppApiAsync(null, null, Call("create_platform_tenant")));
        await AssertDeniedAsync(Ana, null, Call("create_tenant"));
        await AssertDeniedAsync(Admin, null, Call("create_tenant"));
        await AssertDeniedAsync(Ana, null, "insert into public.tenants (id, name, slug, business_type, status) values (gen_random_uuid(), 'x', 'sql-directo', 'ACADEMY', 'ACTIVE')");
        await AssertDeniedAsync(Ana, null, $"insert into public.platform_admins (user_id) values ('{Ana}')");
        await AssertDeniedAsync(Admin, null, $"update public.platform_admins set user_id = '{Ana}'");
        Assert.Equal(0L, await AsAppApiAsync(Ana, null, "select count(*) from public.platform_admins"));
        Assert.Equal(1L, await AsAppApiAsync(Admin, null, "select count(*) from public.platform_admins"));
        await AssertDeniedAsync(Admin, null, "set role authenticated; " + Call("create_platform_tenant"));
        Assert.Equal(before, await CountAllAsync());
    }

    [Theory]
    [InlineData("anon", FunctionSignature, false)]
    [InlineData("authenticated", FunctionSignature, false)]
    [InlineData("service_role", FunctionSignature, false)]
    [InlineData("app_api", FunctionSignature, true)]
    [InlineData("anon", InnerSignature, false)]
    [InlineData("authenticated", InnerSignature, false)]
    [InlineData("service_role", InnerSignature, false)]
    [InlineData("app_api", InnerSignature, false)]
    public async Task Only_app_api_can_execute_the_public_function(string role, string signature, bool allowed) =>
        Assert.Equal(allowed, await db.ScalarAsync<bool>($"select has_function_privilege('{role}', '{signature}', 'execute')"));

    // Criterio 8.
    [Fact]
    public async Task Concurrent_creations_get_different_slugs()
    {
        await using var factory = new TenantApiFactory(db.AppApiConnectionString);
        using HttpClient client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(Admin));
        var request = new { name = $"Simultanea {Guid.NewGuid().ToString("N")[..8]}", businessType = "ACADEMY", ownerEmail = "ana.owner@test.com" };

        HttpResponseMessage[] responses = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => client.PostAsJsonAsync(new Uri(Url, UriKind.Relative), request)));

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.Created, r.StatusCode));
        string?[] slugs = await Task.WhenAll(responses.Select(async r => (await r.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("slug").GetString()));
        Assert.Equal(5, slugs.Distinct().Count());
    }

    // Criterio 2: un miembro no crea ni cambia invitaciones OWNER.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    public async Task Members_cannot_create_or_change_owner_invitations(string role)
    {
        Guid user = role == "OWNER" ? Ana : Gloria;
        var owner = Guid.NewGuid();
        var staff = Guid.NewGuid();
        await db.ExecuteAsync($"insert into tenant_invitations (id, tenant_id, email, role, token_hash, expires_at) values ('{owner}', '{Pumas}', 'o@owner.test', 'OWNER', '{owner:N}', now()), ('{staff}', '{Pumas}', 's@owner.test', 'STAFF', '{staff:N}', now())");
        try
        {
            await AssertDeniedAsync(user, Pumas, $"insert into public.tenant_invitations (id, tenant_id, email, role, token_hash, expires_at) values (gen_random_uuid(), '{Pumas}', 'n@owner.test', 'OWNER', '{Guid.NewGuid():N}', now())");
            await AssertDeniedAsync(user, Pumas, $"update public.tenant_invitations set role = 'OWNER' where id = '{staff}'");
            Assert.Equal(0L, await AsAppApiAsync(user, Pumas, $"with u as (update public.tenant_invitations set email = 'z@owner.test' where id = '{owner}' returning 1) select count(*) from u"));
            Assert.Equal(1L, await AsAppApiAsync(user, Pumas, $"with u as (update public.tenant_invitations set email = 'z@owner.test' where id = '{staff}' returning 1) select count(*) from u"));
        }
        finally
        {
            await db.ExecuteAsync($"delete from tenant_invitations where id in ('{owner}', '{staff}')");
        }
    }

    private static string Call(string function) =>
        $"select public.{function}(gen_random_uuid(), gen_random_uuid(), 'X', 'sql-directo', 'ACADEMY', 'x@owner.test', '{Guid.NewGuid():N}', null)";

    private static string NewSlug() => $"club-{Guid.NewGuid().ToString("N")[..12]}";

    private async Task<(Guid Id, string Email)> CreateUserAsync(bool confirmed)
    {
        var id = Guid.NewGuid();
        string email = $"{id:N}@owner.test";
        await db.ExecuteAsync($"insert into auth.users (id, email, email_confirmed_at) values ('{id}', '{email}', {(confirmed ? "now()" : "null")})");
        return (id, email);
    }

    private async Task<HttpResponseMessage> PostAsync(Guid? user, object body)
    {
        await using var factory = new TenantApiFactory(db.AppApiConnectionString);
        using HttpClient client = factory.CreateClient();
        if (user is { } id)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(id));
        }

        HttpResponseMessage response = await client.PostAsJsonAsync(new Uri(Url, UriKind.Relative), body);
        await response.Content.LoadIntoBufferAsync();
        return response;
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(code, body.GetProperty("code").GetString());
        Assert.True(body.TryGetProperty("traceId", out _));
    }

    private Task<long> CountAsync(string from) => db.ScalarAsync<long>($"select count(*) from public.{from}");

    private Task<long> CountAllAsync() => db.ScalarAsync<long>(
        "select (select count(*) from tenants) + (select count(*) from tenant_members) + (select count(*) from tenant_invitations) + (select count(*) from audit_logs) + (select count(*) from platform_admins)");

    private async Task<object?> AsAppApiAsync(Guid? user, Guid? tenant, string sql)
    {
        await using var connection = new NpgsqlConnection(db.AppApiConnectionString);
        await connection.OpenAsync();
        await using var set = new NpgsqlCommand("select set_config('request.jwt.claims', @c, false), set_config('request.jwt.claim.sub', @s, false), set_config('app.tenant_id', @t, false)", connection);
        set.Parameters.AddWithValue("c", user is null ? string.Empty : $"{{\"sub\":\"{user}\",\"role\":\"authenticated\"}}");
        set.Parameters.AddWithValue("s", user?.ToString() ?? string.Empty);
        set.Parameters.AddWithValue("t", tenant?.ToString() ?? string.Empty);
        await set.ExecuteNonQueryAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        return await command.ExecuteScalarAsync();
    }

    private async Task AssertDeniedAsync(Guid? user, Guid? tenant, string sql)
    {
        var error = await Assert.ThrowsAsync<PostgresException>(() => AsAppApiAsync(user, tenant, sql));
        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, error.SqlState);
    }
}
