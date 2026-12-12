using Npgsql;

namespace AcademyPlatform.Integration.Tests;

/// <summary>
/// HU-00.10: with the REAL permissions of the supabase/postgres image (Supabase default privileges included), neither <c>anon</c> nor <c>authenticated</c>
/// (nor <c>app_api</c> with <c>set role authenticated</c>) touch any <c>public</c> table: RLS does not stop <c>TRUNCATE</c>, so the permission itself must not exist.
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

    // [Int] anon and authenticated have no privilege on any table or sequence in public.
    [Theory]
    [InlineData("anon")]
    [InlineData("authenticated")]
    public async Task Supabase_client_roles_have_no_privileges_on_public_tables_or_sequences(string role)
    {
        Assert.Null(await TablePrivilegeOffendersAsync(role));
        Assert.Null(await SequencePrivilegeOffendersAsync(role));
    }

    // [Int] A table created later by the migrator gives anon and authenticated no permissions either (default privileges); app_api keeps its own.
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

    // [Int] Direct app_api keeps its legitimate select/insert/update and has no DELETE, TRUNCATE or REFERENCES/TRIGGER on any table.
    // The only exceptions are DELETE on guardian_links, package_items and player_positions, pure relations (HU-02.09, HU-04.02, HU-02.05). In tenants it only updates name, updated_at and updated_by (HU-01.10).
    [Fact]
    public async Task App_api_keeps_only_its_legitimate_privileges()
    {
        Assert.True(await db.ScalarAsync<bool>("select has_table_privilege('app_api', 'public.tenants', 'SELECT') and has_column_privilege('app_api', 'public.tenants', 'name', 'UPDATE') and has_table_privilege('app_api', 'public.tenant_members', 'INSERT')"));
        Assert.False(await db.ScalarAsync<bool>("select has_table_privilege('app_api', 'public.tenants', 'UPDATE') or has_column_privilege('app_api', 'public.tenants', 'slug', 'UPDATE') or has_column_privilege('app_api', 'public.tenants', 'status', 'UPDATE')"));
        Assert.Equal("guardian_links:DELETE, package_items:DELETE, player_positions:DELETE", await db.ScalarAsync<string>("""
            select string_agg(c.relname || ':' || p, ', ' order by c.relname, p)
            from pg_class c cross join unnest(array['DELETE','TRUNCATE','REFERENCES','TRIGGER']) p
            where c.relnamespace = 'public'::regnamespace and c.relkind in ('r', 'p', 'v', 'm', 'f') and has_table_privilege('app_api', c.oid, p)
            """));
    }

    // [Int] app_api with "set role authenticated" cannot touch public tables (nor TRUNCATE, which RLS does not stop).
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
