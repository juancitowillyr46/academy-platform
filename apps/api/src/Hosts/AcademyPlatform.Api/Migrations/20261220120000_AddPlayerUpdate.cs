using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-02.12: OWNER and ADMIN update <c>players</c>. No model changes.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261220120000_AddPlayerUpdate")]
    public partial class AddPlayerUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            using var stream = typeof(AddPlayerUpdate).Assembly.GetManifestResourceStream("database.policies.players.sql")
                ?? throw new InvalidOperationException("Missing resource database.policies.players.sql.");
            using var reader = new StreamReader(stream);
            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("drop policy if exists players_update on public.players;");
        }
    }
}
