using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-01.01: <c>platform_admins</c>, las funciones del alta de academia y las invitaciones OWNER (solo las crea el alta).
    /// <c>Down</c> falla si ya hay invitaciones OWNER, para no borrar datos.
    /// </summary>
    public partial class AddPlatformAdminsAndCreateTenant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.DropCheckConstraint(
                name: "ck_tenant_invitations_role",
                table: "tenant_invitations");

            migrationBuilder.CreateTable(
                name: "platform_admins",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_platform_admins", x => x.user_id);
                });

            migrationBuilder.AddCheckConstraint(
                name: "ck_tenant_invitations_role",
                table: "tenant_invitations",
                sql: "role in ('OWNER', 'ADMIN', 'STAFF', 'VIEWER')");

            // FK a auth.users (esquema de Supabase, fuera del modelo de EF).
            foreach (string column in new[] { "user_id", "created_by", "updated_by" })
            {
                migrationBuilder.Sql($"alter table public.platform_admins add constraint fk_platform_admins_users_{column} foreign key ({column}) references auth.users (id);");
            }

            // B1 y B5. Los privilegios por defecto le darían a app_api escritura sobre la tabla nueva.
            migrationBuilder.Sql("alter table public.platform_admins enable row level security;");
            migrationBuilder.Sql("revoke all on table public.platform_admins from anon, authenticated;");
            migrationBuilder.Sql("revoke insert, update, delete, truncate on table public.platform_admins from app_api;");
            migrationBuilder.Sql(Read("database.policies.platform_admins.sql"));
            migrationBuilder.Sql(Read("database.policies.tenant_invitations.sql"));
            migrationBuilder.Sql(Read("database.functions.create_tenant.sql"));
            migrationBuilder.Sql(Read("database.functions.create_platform_tenant.sql"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("drop function if exists public.create_platform_tenant(uuid, uuid, text, text, text, text, text, text);");
            migrationBuilder.Sql("drop function if exists public.create_tenant(uuid, uuid, text, text, text, text, text, text);");

            migrationBuilder.DropTable(
                name: "platform_admins");

            migrationBuilder.DropCheckConstraint(
                name: "ck_tenant_invitations_role",
                table: "tenant_invitations");

            migrationBuilder.AddCheckConstraint(
                name: "ck_tenant_invitations_role",
                table: "tenant_invitations",
                sql: "role in ('ADMIN', 'STAFF', 'VIEWER')");
        }

        private static string Read(string resource)
        {
            using var stream = typeof(AddPlatformAdminsAndCreateTenant).Assembly.GetManifestResourceStream(resource)
                ?? throw new InvalidOperationException($"Falta el recurso {resource}.");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
