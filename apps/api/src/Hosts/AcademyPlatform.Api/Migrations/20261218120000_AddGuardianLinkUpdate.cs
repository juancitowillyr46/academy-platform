using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-02.04: OWNER and ADMIN update <c>guardian_links</c>. No model changes.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261218120000_AddGuardianLinkUpdate")]
    public partial class AddGuardianLinkUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            using var stream = typeof(AddGuardianLinkUpdate).Assembly.GetManifestResourceStream("database.policies.guardian_links.sql")
                ?? throw new InvalidOperationException("Missing resource database.policies.guardian_links.sql.");
            using var reader = new StreamReader(stream);
            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("drop policy if exists guardian_links_update on public.guardian_links;");
        }
    }
}
