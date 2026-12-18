using AcademyPlatform.Integration.Tests.Conventions;
using Npgsql;

namespace AcademyPlatform.Integration.Tests;

[Collection(DatabaseTests.Name)]
[Trait("Category", "Verification")]
public sealed class CoreSchemaTests(DatabaseFixture db)
{
    private static readonly string[] CoreTables =
        ["audit_logs", "billing_concepts", "charges", "data_consents", "enrollment_items", "enrollment_packages", "enrollments", "guardian_links", "guardians", "package_items", "payment_allocations", "payments", "people", "platform_admins", "player_positions", "players", "profiles", "receipt_counters", "tenant_branding", "tenant_invitations", "tenant_legal_profiles", "tenant_members", "tenants"];

    // [V] Criterion 1: the initial migration creates the core tables with the conventions of 5.2.
    [Fact]
    public async Task Initial_migration_creates_core_tables_with_conventions()
    {
        string tables = await db.ScalarAsync<string>(
            "select string_agg(table_name, ',' order by table_name) from information_schema.tables " +
            "where table_schema = 'public' and table_type = 'BASE TABLE' and table_name <> '__EFMigrationsHistory'") ?? "";
        Assert.Equal(string.Join(',', CoreTables), tables);

        long badNames = await db.ScalarAsync<long>(
            "select count(*) from information_schema.columns where table_schema = 'public' and (column_name !~ '^[a-z0-9_]+$')");
        Assert.Equal(0, badNames);

        foreach (string table in CoreTables)
        {
            Assert.Equal(1, await db.ScalarAsync<long>(ColumnCount(table, "created_at", "timestamp with time zone")));
            long updated = await db.ScalarAsync<long>(ColumnCount(table, "updated_at", "timestamp with time zone"));
            Assert.Equal(table == "audit_logs" ? 0 : 1, updated);
        }

        foreach (string table in CoreTables.Except(["guardian_links", "guardians", "package_items", "platform_admins", "player_positions", "players", "receipt_counters", "tenant_branding", "tenant_legal_profiles"]))
        {
            Assert.Equal(1, await db.ScalarAsync<long>(ColumnCount(table, "id", "uuid")));
        }
    }

    [Fact]
    public async Task Check_constraints_use_uppercase_codes_and_reject_other_values()
    {
        long lowercase = await db.ScalarAsync<long>(
            "select count(*) from pg_constraint c join pg_class t on t.oid = c.conrelid " +
            "where c.contype = 'c' and t.relnamespace = 'public'::regnamespace and c.conname like 'ck\\_%' " +
            "and c.conname not like 'ck\\_tenants\\_slug' and c.conname not like '%color' and c.conname not like '%email' " +
            "and pg_get_constraintdef(c.oid) ~ '''[a-z]'");
        Assert.Equal(0, lowercase);

        var ex = await Assert.ThrowsAsync<PostgresException>(() => db.ExecuteAsync(
            "insert into public.tenants (id, name, slug, business_type, status) " +
            "values (gen_random_uuid(), 'X', 'x-bad', 'ACADEMY', 'active')"));
        Assert.Equal(PostgresErrorCodes.CheckViolation, ex.SqlState);
    }

    [Fact]
    public async Task Every_registered_enum_matches_its_column_check()
    {
        await using var connection = new NpgsqlConnection(db.AdminConnectionString);
        await connection.OpenAsync();

        var differences = await EnumCheckVerifier.VerifyAsync(connection, EnumColumns.All);

        Assert.Empty(differences);
    }

    [Fact]
    public async Task Unique_indexes_exist()
    {
        Assert.Equal(1, await db.ScalarAsync<long>(UniqueIndex("tenants", "slug")));
        Assert.Equal(1, await db.ScalarAsync<long>(UniqueIndex("tenant_members", "tenant_id, user_id")));
        Assert.Equal(1, await db.ScalarAsync<long>(UniqueIndex("tenant_invitations", "token_hash")));

        var ex = await Assert.ThrowsAsync<PostgresException>(() => db.ExecuteAsync(
            "insert into public.tenants (id, name, slug, business_type, status) " +
            "values (gen_random_uuid(), 'Otra', 'los-pumas', 'ACADEMY', 'ACTIVE')"));
        Assert.Equal(PostgresErrorCodes.UniqueViolation, ex.SqlState);
    }

    [Fact]
    public async Task Rls_is_enabled_on_every_core_table()
    {
        long withoutRls = await db.ScalarAsync<long>(
            "select count(*) from pg_class where relnamespace = 'public'::regnamespace and relkind = 'r' " +
            "and relname <> '__EFMigrationsHistory' and not relrowsecurity");
        Assert.Equal(0, withoutRls);

        // A view without security_invoker reads as its owner and skips the RLS of its tables.
        long viewsWithoutInvoker = await db.ScalarAsync<long>(
            "select count(*) from pg_class where relnamespace = 'public'::regnamespace and relkind = 'v' " +
            "and not coalesce('security_invoker=true' = any(reloptions), false)");
        Assert.Equal(0, viewsWithoutInvoker);
    }

    private static string ColumnCount(string table, string column, string type) =>
        $"select count(*) from information_schema.columns where table_schema = 'public' and table_name = '{table}' " +
        $"and column_name = '{column}' and data_type = '{type}'";

    private static string UniqueIndex(string table, string columns) =>
        $"select count(*) from pg_indexes where schemaname = 'public' and tablename = '{table}' " +
        $"and indexdef ilike 'create unique index %({columns})%'";
}
