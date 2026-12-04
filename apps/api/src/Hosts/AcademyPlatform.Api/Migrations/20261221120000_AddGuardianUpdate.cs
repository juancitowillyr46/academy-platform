using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-02.11: OWNER and ADMIN update <c>guardians</c> (soft delete). No model changes.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261221120000_AddGuardianUpdate")]
    public partial class AddGuardianUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            using var stream = typeof(AddGuardianUpdate).Assembly.GetManifestResourceStream("database.policies.guardians.sql")
                ?? throw new InvalidOperationException("Missing resource database.policies.guardians.sql.");
            using var reader = new StreamReader(stream);
            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("drop policy if exists guardians_update on public.guardians;");
        }
    }
}
