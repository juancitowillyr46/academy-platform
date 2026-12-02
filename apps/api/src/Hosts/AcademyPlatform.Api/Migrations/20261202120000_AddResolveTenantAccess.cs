using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>Instala <c>resolve_tenant_access</c> (B3, HU-00.04) desde <c>database/functions/</c>. Sin cambios en tablas.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261202120000_AddResolveTenantAccess")]
    public partial class AddResolveTenantAccess : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            using var stream = typeof(AddResolveTenantAccess).Assembly.GetManifestResourceStream("database.functions.resolve_tenant_access.sql")
                ?? throw new InvalidOperationException("Falta el recurso database/functions/resolve_tenant_access.sql.");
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
