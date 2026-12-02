using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// B5 (HU-00.05): instala <c>is_member</c>, <c>has_role</c>, la nueva firma de <c>resolve_tenant_access</c> y las políticas RLS
    /// desde <c>database/</c>. Sin cambios en tablas.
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
            // Las políticas son "to app_api": el rol debe existir al migrar. Misma definición que database/roles/app_api.sql (idempotente);
            // los grants y la contraseña siguen en ese archivo.
            migrationBuilder.Sql(
                "do $$ begin if not exists (select from pg_roles where rolname = 'app_api') then create role app_api login noinherit nobypassrls nosuperuser nocreatedb nocreaterole; end if; end $$;");
            // B1: el historial de migraciones de EF también vive en public; sin políticas, app_api no lo lee (el migrador es propietario y no se ve afectado).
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
                ?? throw new InvalidOperationException($"Falta el recurso {resource}.");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
