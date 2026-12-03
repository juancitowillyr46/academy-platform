using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// B5 (HU-00.05): installs <c>is_member</c>, <c>has_role</c>, the new signature of <c>resolve_tenant_access</c> and the RLS policies
    /// from <c>database/</c>. No table changes.
    /// </summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261203120000_AddRlsPolicies")]
    public partial class AddRlsPolicies : Migration
    {
        private static readonly string[] Tables =
            ["audit_logs", "profiles", "tenant_branding", "tenant_invitations", "tenant_legal_profiles", "tenant_members", "tenants"];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            // Policies are "to app_api": the role must exist when migrating. Same definition as database/roles/app_api.sql (idempotent);
            // grants and the password stay in that file.
            migrationBuilder.Sql(
                "do $$ begin if not exists (select from pg_roles where rolname = 'app_api') then create role app_api login noinherit nobypassrls nosuperuser nocreatedb nocreaterole; end if; end $$;");
            // B1: EF's migration history also lives in public; without policies app_api cannot read it (the migrator owns it and is not affected).
            migrationBuilder.Sql("alter table public.\"__EFMigrationsHistory\" enable row level security;");
            migrationBuilder.Sql(Read("database.functions.is_member.sql"));
            migrationBuilder.Sql(Read("database.functions.resolve_tenant_access.sql"));
            foreach (string table in Tables)
            {
                migrationBuilder.Sql(Read($"database.policies.{table}.sql"));
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            foreach (string table in Tables)
            {
                foreach (string op in new[] { "select", "insert", "update", "delete" })
                {
                    migrationBuilder.Sql($"drop policy if exists {table}_{op} on public.{table};");
                }
            }

            migrationBuilder.Sql("alter table public.\"__EFMigrationsHistory\" disable row level security;");
            migrationBuilder.Sql("drop function if exists public.resolve_tenant_access(uuid);");
            migrationBuilder.Sql("drop function if exists public.has_role(uuid, text[]);");
            migrationBuilder.Sql("drop function if exists public.is_member(uuid);");
        }

        private static string Read(string resource)
        {
            using var stream = typeof(AddRlsPolicies).Assembly.GetManifestResourceStream(resource)
                ?? throw new InvalidOperationException($"Missing resource {resource}.");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
