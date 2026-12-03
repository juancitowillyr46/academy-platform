using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-01.01: <c>platform_admins</c>, the academy creation functions and OWNER invitations (only academy creation makes them).
    /// <c>Down</c> fails if OWNER invitations already exist, so no data is deleted.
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

            // FKs to auth.users (Supabase schema, outside the EF model).
            foreach (string column in new[] { "user_id", "created_by", "updated_by" })
            {
                migrationBuilder.Sql($"alter table public.platform_admins add constraint fk_platform_admins_users_{column} foreign key ({column}) references auth.users (id);");
            }

            // B1 and B5. Default privileges would let app_api write to the new table.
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
                ?? throw new InvalidOperationException($"Missing resource {resource}.");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
