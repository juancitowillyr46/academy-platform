using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-01.02: función <c>list_my_tenants</c>. Sin cambios de modelo.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261209120000_AddListMyTenants")]
    public partial class AddListMyTenants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            using var stream = typeof(AddListMyTenants).Assembly.GetManifestResourceStream("database.functions.list_my_tenants.sql")
                ?? throw new InvalidOperationException("Falta el recurso database.functions.list_my_tenants.sql.");
            using var reader = new StreamReader(stream);
            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("drop function if exists public.list_my_tenants();");
        }
    }
}
