using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-02.23: STAFF inserts in <c>player_positions</c>, to register a player with their positions. No model changes.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261229120000_AllowStaffToAddPositions")]
    public partial class AllowStaffToAddPositions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            const string name = "database.policies.player_positions.sql";
            using var stream = typeof(AllowStaffToAddPositions).Assembly.GetManifestResourceStream(name)
                ?? throw new InvalidOperationException($"Missing resource {name}.");
            using var reader = new StreamReader(stream);
            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("""
                alter policy player_positions_insert on public.player_positions
                  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));
                """);
        }
    }
}
