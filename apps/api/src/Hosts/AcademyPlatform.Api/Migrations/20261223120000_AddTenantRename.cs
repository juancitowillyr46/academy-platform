using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-01.10: only the OWNER renames the academy (policy <c>tenants_update</c>) and <c>app_api</c> may update only name, updated_at and updated_by in
    /// <c>tenants</c>. <c>database/roles/app_api.sql</c> repeats the revoke because it runs AFTER the migrations with a general grant.
    /// <c>tenant_branding.display_name</c> becomes optional: without it the app shows the academy's name.
    /// </summary>
    public partial class AddTenantRename : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.AlterColumn<string>(
                name: "display_name",
                table: "tenant_branding",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.Sql(Read("database.policies.tenants.sql"));
            migrationBuilder.Sql("""
                revoke update on table public.tenants from app_api;
                grant update (name, updated_at, updated_by) on table public.tenants to app_api;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);

            // No grant back: before this migration app_api changed nothing in tenants (no update policy).
            migrationBuilder.Sql("drop policy if exists tenants_update on public.tenants;");
            migrationBuilder.Sql("update public.tenant_branding b set display_name = t.name from public.tenants t where t.id = b.tenant_id and b.display_name is null;");
            migrationBuilder.AlterColumn<string>(
                name: "display_name",
                table: "tenant_branding",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }

        private static string Read(string name)
        {
            using var stream = typeof(AddTenantRename).Assembly.GetManifestResourceStream(name)
                ?? throw new InvalidOperationException($"Missing resource {name}.");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
