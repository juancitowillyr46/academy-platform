using Npgsql;

namespace AcademyPlatform.Integration.Tests;

/// <summary>
/// HU-00.10: con los permisos REALES de la imagen supabase/postgres (default privileges de Supabase incluidos), ni <c>anon</c> ni <c>authenticated</c>
/// (ni <c>app_api</c> con <c>set role authenticated</c>) tocan ninguna tabla de <c>public</c>: RLS no frena <c>TRUNCATE</c>, así que el permiso mismo no debe existir.
/// </summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class DatabasePrivilegesTests(DatabaseFixture db)
{
    private const string TablePrivileges = "'SELECT','INSERT','UPDATE','DELETE','TRUNCATE','REFERENCES','TRIGGER'";

    private Task<string?> TablePrivilegeOffendersAsync(string role) => db.ScalarAsync<string>($"""
        select string_agg(c.relname || ':' || p, ', ' order by c.relname, p)
        from pg_class c cross join unnest(array[{TablePrivileges}]) p
        where c.relnamespace = 'public'::regnamespace and c.relkind in ('r', 'p', 'v', 'm', 'f')
          and has_table_privilege('{role}', c.oid, p)
        """);

    private Task<string?> SequencePrivilegeOffendersAsync(string role) => db.ScalarAsync<string>($"""
        select string_agg(c.relname || ':' || p, ', ' order by c.relname, p)
        from pg_class c cross join unnest(array['USAGE','SELECT','UPDATE']) p
        where c.relnamespace = 'public'::regnamespace and c.relkind = 'S'
          and has_sequence_privilege('{role}', c.oid, p)
        """);

    // [Int] anon y authenticated no tienen ningún privilegio sobre ninguna tabla ni secuencia de public.
    [Theory]
    [InlineData("anon")]
    [InlineData("authenticated")]
    public async Task Supabase_client_roles_have_no_privileges_on_public_tables_or_sequences(string role)
    {
        Assert.Null(await TablePrivilegeOffendersAsync(role));
        Assert.Null(await SequencePrivilegeOffendersAsync(role));
    }

    // [Int] Una tabla creada después por el migrador tampoco da permisos a anon ni authenticated (default privileges); app_api conserva los suyos.
    [Fact]
    public async Task A_table_created_later_by_the_migrator_gives_no_privileges_to_client_roles()
    {
        await db.ExecuteAsync("drop table if exists public.zz_privilege_probe; create table public.zz_privilege_probe (id serial primary key);");
        try
        {
            foreach (string role in new[] { "anon", "authenticated" })
            {
                Assert.False(await db.ScalarAsync<bool>($"select has_table_privilege('{role}', 'public.zz_privilege_probe', 'SELECT')"), $"{role} SELECT");
                Assert.False(await db.ScalarAsync<bool>($"select has_table_privilege('{role}', 'public.zz_privilege_probe', 'TRUNCATE')"), $"{role} TRUNCATE");
                Assert.False(await db.ScalarAsync<bool>($"select has_sequence_privilege('{role}', 'public.zz_privilege_probe_id_seq', 'USAGE')"), $"{role} sequence");
            }

            Assert.True(await db.ScalarAsync<bool>("select has_table_privilege('app_api', 'public.zz_privilege_probe', 'INSERT')"));
            Assert.False(await db.ScalarAsync<bool>("select has_table_privilege('app_api', 'public.zz_privilege_probe', 'TRUNCATE')"));
        }
        finally
        {
            await db.ExecuteAsync("drop table if exists public.zz_privilege_probe");
        }
    }

    // [Int] app_api directo conserva select/insert/update legítimos y no tiene DELETE, TRUNCATE ni REFERENCES/TRIGGER en ninguna tabla.
    [Fact]
    public async Task App_api_keeps_only_its_legitimate_privileges()
    {
        Assert.True(await db.ScalarAsync<bool>("select has_table_privilege('app_api', 'public.tenants', 'SELECT') and has_table_privilege('app_api', 'public.tenants', 'UPDATE') and has_table_privilege('app_api', 'public.tenant_members', 'INSERT')"));
        Assert.Null(await db.ScalarAsync<string>("""
            select string_agg(c.relname || ':' || p, ', ')
            from pg_class c cross join unnest(array['DELETE','TRUNCATE','REFERENCES','TRIGGER']) p
            where c.relnamespace = 'public'::regnamespace and c.relkind in ('r', 'p', 'v', 'm', 'f') and has_table_privilege('app_api', c.oid, p)
            """));
    }

    // [Int] app_api con "set role authenticated" no puede tocar tablas de public (ni TRUNCATE, que RLS no frena).
    [Theory]
    [InlineData("truncate public.audit_logs")]
    [InlineData("truncate public.tenants cascade")]
    [InlineData("select count(*) from public.tenants")]
    [InlineData("insert into public.audit_logs (id, tenant_id, actor_type, action, entity) values (gen_random_uuid(), '20000000-0000-0000-0000-000000000001', 'USER', 'CREATE', 'x')")]
    [InlineData("update public.tenants set name = name")]
    [InlineData("delete from public.tenant_members")]
    public async Task App_api_cannot_use_set_role_authenticated_to_reach_public_tables(string statement)
    {
        await using var connection = new NpgsqlConnection(db.AppApiConnectionString);
        await connection.OpenAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();
        await using (var setRole = new NpgsqlCommand("set local role authenticated", connection, transaction))
        {
            await setRole.ExecuteNonQueryAsync();
        }

        await using var command = new NpgsqlCommand(statement, connection, transaction);
        PostgresException error = await Assert.ThrowsAsync<PostgresException>(() => command.ExecuteNonQueryAsync());
        Assert.Equal("42501", error.SqlState);
        await transaction.RollbackAsync();
    }
}
