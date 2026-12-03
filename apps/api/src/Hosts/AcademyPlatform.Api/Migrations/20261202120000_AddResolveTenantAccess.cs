using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>Installs <c>resolve_tenant_access</c> (B3, HU-00.04) from <c>database/functions/</c>. No table changes.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261202120000_AddResolveTenantAccess")]
    public partial class AddResolveTenantAccess : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            using var stream = typeof(AddResolveTenantAccess).Assembly.GetManifestResourceStream("database.functions.resolve_tenant_access.sql")
                ?? throw new InvalidOperationException("Missing resource database/functions/resolve_tenant_access.sql.");
            using var reader = new StreamReader(stream);
            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("drop function if exists public.resolve_tenant_access(uuid, uuid);");
        }
    }
}
