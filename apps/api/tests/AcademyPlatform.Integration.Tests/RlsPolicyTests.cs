using System.Net.Http.Headers;
using System.Net.Http.Json;
using AcademyPlatform.Integration.Tests.Tenancy;
using Npgsql;

namespace AcademyPlatform.Integration.Tests;

/// <summary>HU-00.05: RLS (B1, B5). Todas las consultas conectan como <c>app_api</c> y fijan la sesión como lo hace la API.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class RlsPolicyTests(DatabaseFixture db)
{
    private static readonly Guid Pumas = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid Tigres = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid Ana = Guid.Parse("10000000-0000-0000-0000-000000000001");      // OWNER Pumas
    private static readonly Guid Elena = Guid.Parse("10000000-0000-0000-0000-000000000002");    // STAFF DISABLED Pumas
    private static readonly Guid Diego = Guid.Parse("10000000-0000-0000-0000-000000000003");    // STAFF Pumas
    private static readonly Guid Gloria = Guid.Parse("10000000-0000-0000-0000-000000000005");   // ADMIN Pumas, OWNER Tigres

    private static readonly string[] AllTables =
        ["tenants", "tenant_members", "tenant_invitations", "audit_logs", "tenant_branding", "tenant_legal_profiles", "profiles"];

    private async Task<NpgsqlConnection> OpenAsync(Guid? user, Guid? tenant)
    {
        var connection = new NpgsqlConnection(db.AppApiConnectionString);
        await connection.OpenAsync();
        await using var set = new NpgsqlCommand("select set_config('request.jwt.claims', @c, false), set_config('request.jwt.claim.sub', @s, false), set_config('app.tenant_id', @t, false)", connection);
        set.Parameters.AddWithValue("c", user is null ? string.Empty : $"{{\"sub\":\"{user}\",\"role\":\"authenticated\"}}");
        set.Parameters.AddWithValue("s", user?.ToString() ?? string.Empty);
        set.Parameters.AddWithValue("t", tenant?.ToString() ?? string.Empty);
        await set.ExecuteNonQueryAsync();
        return connection;
    }

    private async Task<long> CountAsync(Guid? user, Guid? tenant, string sql)
    {
        await using NpgsqlConnection connection = await OpenAsync(user, tenant);
        await using var command = new NpgsqlCommand(sql, connection);
        return (long)(await command.ExecuteScalarAsync())!;
    }

    private async Task<int> ExecuteAsync(Guid? user, Guid? tenant, string sql)
    {
        await using NpgsqlConnection connection = await OpenAsync(user, tenant);
        await using var command = new NpgsqlCommand(sql, connection);
        return await command.ExecuteNonQueryAsync();
    }

    // [Int] Criterio 1: todas las tablas de public tienen RLS activo.
    [Fact]
    public async Task Every_public_table_has_rls_enabled()
    {
        long without = await db.ScalarAsync<long>("select count(*) from pg_tables where schemaname = 'public' and not rowsecurity");
        long total = await db.ScalarAsync<long>("select count(*) from pg_tables where schemaname = 'public'");
        Assert.Equal(0, without);
        Assert.True(total >= AllTables.Length);
    }

    // [Int] Criterio 3 (la más importante): lo que IgnoreQueryFilters() alcanzaría en B, Postgres no lo devuelve.
    [Fact]
    public async Task Member_of_A_cannot_read_B_even_without_application_filters()
    {
        Assert.Equal(1, await CountAsync(Ana, Pumas, "select count(*) from public.tenants"));
        Assert.Equal(0, await CountAsync(Ana, Pumas, $"select count(*) from public.tenants where id = '{Tigres}'"));
        foreach (string table in AllTables.Where(t => t is not ("tenants" or "profiles")))
        {
            Assert.Equal(0, await CountAsync(Ana, Pumas, $"select count(*) from public.{table} where tenant_id = '{Tigres}'"));
        }

        // Ana no es miembro de Tigres: aunque la ruta diga Tigres, no ve nada.
        foreach (string table in AllTables.Where(t => t is not ("tenants" or "profiles")))
        {
            Assert.Equal(0, await CountAsync(Ana, Tigres, $"select count(*) from public.{table}"));
        }

        Assert.Equal(0, await CountAsync(Ana, Tigres, "select count(*) from public.tenants"));
    }

    // [Int] Criterio 3 (notas de HU-00.04): miembro de A y B no escribe en B desde la ruta de A; update/delete no afectan filas.
    [Fact]
    public async Task Person_in_two_academies_cannot_write_to_the_other_from_the_route_of_the_first()
    {
        await Assert.ThrowsAsync<PostgresException>(() => ExecuteAsync(Gloria, Pumas,
            $"insert into public.tenant_invitations (id, tenant_id, email, role, token_hash, expires_at) values (gen_random_uuid(), '{Tigres}', 'x@test.com', 'STAFF', 'h-{Guid.NewGuid()}', now() + interval '1 day')"));
        Assert.Equal(0, await ExecuteAsync(Gloria, Pumas, $"update public.tenant_branding set display_name = 'hack' where tenant_id = '{Tigres}'"));
        Assert.Equal(0, await ExecuteAsync(Gloria, Pumas, $"update public.tenant_members set status = 'DISABLED' where tenant_id = '{Tigres}'"));
        Assert.Equal(1, await ExecuteAsync(Gloria, Tigres, $"update public.tenant_branding set display_name = display_name where tenant_id = '{Tigres}'"));
        Assert.Equal("Tigres FC", await db.ScalarAsync<string>($"select display_name from public.tenant_branding where tenant_id = '{Tigres}'"));
        // Con la ruta de A solo ve las filas de A, aunque sea miembro de B.
        Assert.Equal(0, await CountAsync(Gloria, Pumas, $"select count(*) from public.tenant_members where tenant_id = '{Tigres}'"));
    }

    // [Int] Criterio 3: sin usuario o sin academia en la sesión, ninguna tabla devuelve filas.
    [Fact]
    public async Task Session_without_user_or_tenant_sees_nothing()
    {
        foreach (string table in AllTables)
        {
            Assert.Equal(0, await CountAsync(null, null, $"select count(*) from public.{table}"));
            Assert.Equal(0, await CountAsync(null, Pumas, $"select count(*) from public.{table}"));
            if (table != "profiles")
            {
                Assert.Equal(0, await CountAsync(Ana, null, $"select count(*) from public.{table}"));
            }
        }
    }

    // [Int] Criterio 4: un STAFF no borra lo reservado a OWNER/ADMIN; un miembro DISABLED no ve nada.
    [Fact]
    public async Task Staff_cannot_delete_what_is_reserved_to_owner_or_admin()
    {
        var id = Guid.NewGuid();
        await db.ExecuteAsync($"""
            insert into public.tenant_invitations (id, tenant_id, email, role, token_hash, expires_at)
            values ('{id}', '{Pumas}', 'rls@test.com', 'STAFF', 'rls-{id}', now() + interval '1 day');
            grant delete on public.tenant_invitations to app_api;
            """);
        try
        {
            Assert.Equal(0, await ExecuteAsync(Diego, Pumas, $"delete from public.tenant_invitations where id = '{id}'"));
            Assert.Equal(0, await ExecuteAsync(Gloria, Tigres, $"delete from public.tenant_invitations where id = '{id}'"));
            Assert.Equal(0, await CountAsync(Elena, Pumas, "select count(*) from public.tenant_members"));
            Assert.Equal(1, await db.ScalarAsync<long>($"select count(*) from public.tenant_invitations where id = '{id}'"));
            Assert.Equal(1, await ExecuteAsync(Ana, Pumas, $"delete from public.tenant_invitations where id = '{id}'"));
        }
        finally
        {
            await db.ExecuteAsync($"revoke delete on public.tenant_invitations from app_api; delete from public.tenant_invitations where id = '{id}'");
        }
    }

    // [Int] Un ADMIN no se asciende a OWNER (política de tenant_members).
    [Fact]
    public async Task Admin_cannot_promote_to_owner()
    {
        await Assert.ThrowsAsync<PostgresException>(() => ExecuteAsync(Gloria, Pumas, $"update public.tenant_members set role = 'OWNER' where tenant_id = '{Pumas}' and user_id = '{Gloria}'"));
    }

    // [Int] Criterio 5: dos peticiones seguidas sobre un pool de UNA conexión no comparten usuario ni academia.
    [Fact]
    public async Task Consecutive_requests_on_the_same_connection_do_not_share_user_or_tenant()
    {
        string pooled = new NpgsqlConnectionStringBuilder(db.AppApiConnectionString) { MaxPoolSize = 1, MinPoolSize = 0, Pooling = true }.ConnectionString;
        using var factory = new TenantApiFactory(pooled);

        async Task<DbSession> SessionAsync(Guid user, Guid tenant)
        {
            using HttpClient client = factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
            using HttpResponseMessage response = await client.GetAsync(new Uri($"/api/v1/tenants/{tenant}/db-session", UriKind.Relative));
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<DbSession>())!;
        }

        DbSession first = await SessionAsync(Ana, Pumas);
        DbSession second = await SessionAsync(Gloria, Tigres);

        Assert.Equal(first.Pid, second.Pid); // misma conexión física
        Assert.Equal(Ana.ToString(), first.UserId);
        Assert.Equal(Pumas.ToString(), first.TenantId);
        Assert.Equal(Gloria.ToString(), second.UserId);
        Assert.Equal(Tigres.ToString(), second.TenantId);

        // Una petición que falla (404 de B3: resolve_tenant_access ya corrió con el usuario) tampoco deja rastro.
        using (HttpClient client = factory.CreateClient())
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(Ana));
            using HttpResponseMessage denied = await client.GetAsync(new Uri($"/api/v1/tenants/{Tigres}/db-session", UriKind.Relative));
            Assert.Equal(System.Net.HttpStatusCode.NotFound, denied.StatusCode);
        }

        // La conexión devuelta al pool no conserva usuario ni academia.
        await using var raw = new NpgsqlConnection(pooled);
        await raw.OpenAsync();
        await using var command = new NpgsqlCommand("select pg_backend_pid(), coalesce(current_setting('request.jwt.claims', true), '') || coalesce(current_setting('request.jwt.claim.sub', true), ''), coalesce(current_setting('app.tenant_id', true), '')", raw);
        await using var reader = await command.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        Assert.Equal(first.Pid, reader.GetInt32(0));
        Assert.Equal(string.Empty, reader.GetString(1));
        Assert.Equal(string.Empty, reader.GetString(2));
    }

    // [Int] resolve_tenant_access toma el usuario de la sesión; funciones con search_path vacío y execute solo para app_api.
    [Fact]
    public async Task Resolve_tenant_access_uses_the_session_user_and_functions_are_hardened()
    {
        Assert.Equal(1, await CountAsync(Ana, null, $"select count(*) from public.resolve_tenant_access('{Pumas}') where member_role = 'OWNER'"));
        Assert.Equal(1, await CountAsync(null, null, $"select count(*) from public.resolve_tenant_access('{Pumas}') where member_id is null"));
        Assert.Equal(0, await CountAsync(Ana, null, $"select count(*) from public.resolve_tenant_access('{Tigres}') where member_id is not null"));

        Assert.Equal(0, await db.ScalarAsync<long>("""
            select count(*) from pg_proc p join pg_namespace n on n.oid = p.pronamespace
            where n.nspname = 'public' and p.proname in ('is_member', 'has_role', 'resolve_tenant_access')
              and not (p.prosecdef and p.provolatile = 's' and p.proconfig @> array['search_path=""'])
            """));
        Assert.Equal(3, await db.ScalarAsync<long>("""
            select count(*) from pg_proc p join pg_namespace n on n.oid = p.pronamespace
            where n.nspname = 'public' and p.proname in ('is_member', 'has_role', 'resolve_tenant_access')
              and has_function_privilege('app_api', p.oid, 'execute')
              and not has_function_privilege('anon', p.oid, 'execute') and not has_function_privilege('authenticated', p.oid, 'execute')
            """));
    }
}
