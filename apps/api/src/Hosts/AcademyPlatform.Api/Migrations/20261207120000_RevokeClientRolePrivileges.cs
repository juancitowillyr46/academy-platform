using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-00.10 (B1): Supabase concede por defecto todos los privilegios de las tablas nuevas de <c>public</c> a <c>anon</c> y <c>authenticated</c>, y RLS no frena
    /// <c>TRUNCATE</c> (un <c>app_api</c> con <c>set role authenticated</c> podía vaciar <c>audit_logs</c>). Se revocan en las tablas y secuencias existentes y en los
    /// privilegios por defecto de cada rol creador de <c>public</c> que el migrador pueda alterar; los que no (p. ej. <c>supabase_admin</c>) se avisan con NOTICE.
    /// No toca a <c>service_role</c> ni la pertenencia de <c>app_api</c> a <c>authenticated</c>. Sin cambios de modelo.
    /// </summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261207120000_RevokeClientRolePrivileges")]
    public partial class RevokeClientRolePrivileges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("revoke all on all tables in schema public from anon, authenticated;");
            migrationBuilder.Sql("revoke all on all sequences in schema public from anon, authenticated;");
            migrationBuilder.Sql("""
                do $$
                declare creator text;
                begin
                  for creator in select distinct d.defaclrole::regrole::text from pg_default_acl d where d.defaclnamespace = 'public'::regnamespace loop
                    begin
                      execute format('alter default privileges for role %s in schema public revoke all on tables from anon, authenticated', creator);
                      execute format('alter default privileges for role %s in schema public revoke all on sequences from anon, authenticated', creator);
                    exception when insufficient_privilege then
                      raise notice 'No se pudieron revocar los privilegios por defecto del rol % (el migrador no es miembro): sus tablas nuevas necesitan un revoke propio.', creator;
                    end;
                  end loop;
                end $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Sin reversa: volver a conceder esos privilegios reabriría las tablas a la API REST de Supabase (B1).
        }
    }
}
