using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-02.09: OWNER and ADMIN delete <c>guardian_links</c>. No model changes.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261219120000_AddGuardianLinkDelete")]
    public partial class AddGuardianLinkDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            using var stream = typeof(AddGuardianLinkDelete).Assembly.GetManifestResourceStream("database.policies.guardian_links.sql")
                ?? throw new InvalidOperationException("Missing resource database.policies.guardian_links.sql.");
            using var reader = new StreamReader(stream);
            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("drop policy if exists guardian_links_delete on public.guardian_links;");
        }
    }
}
