using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-02.05: <c>player_positions</c>, one primary position per player and the others, with RLS (members read, OWNER and ADMIN write).
    /// A pure relation: <c>app_api</c> deletes from it, as from <c>guardian_links</c>; <c>database/roles/app_api.sql</c> repeats the grant.
    /// </summary>
    public partial class AddPlayerPositions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.CreateTable(
                name: "player_positions",
                columns: table => new
                {
                    player_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position = table.Column<string>(type: "text", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_primary = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_player_positions", x => new { x.player_id, x.position });
                    table.CheckConstraint("ck_player_positions_position", "position in ('GOALKEEPER', 'DEFENDER', 'MIDFIELDER', 'FORWARD')");
                    table.ForeignKey(
                        name: "fk_player_positions_players_tenant_id_player_id",
                        columns: x => new { x.tenant_id, x.player_id },
                        principalTable: "players",
                        principalColumns: new[] { "tenant_id", "person_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_player_positions_primary",
                table: "player_positions",
                column: "player_id",
                unique: true,
                filter: "is_primary");

            migrationBuilder.CreateIndex(
                name: "ix_player_positions_tenant_id_player_id",
                table: "player_positions",
                columns: new[] { "tenant_id", "player_id" });

            migrationBuilder.Sql("alter table public.player_positions add constraint fk_player_positions_tenants_tenant_id foreign key (tenant_id) references public.tenants (id);");

            // FKs to auth.users (Supabase schema, outside the EF model).
            foreach (string column in new[] { "created_by", "updated_by" })
            {
                migrationBuilder.Sql($"alter table public.player_positions add constraint fk_player_positions_users_{column} foreign key ({column}) references auth.users (id) on delete set null;");
            }

            // B1 and B5.
            migrationBuilder.Sql("alter table public.player_positions enable row level security;");
            migrationBuilder.Sql("revoke all on table public.player_positions from anon, authenticated;");
            migrationBuilder.Sql("grant select, insert, update, delete on table public.player_positions to app_api;");
            using var stream = typeof(AddPlayerPositions).Assembly.GetManifestResourceStream("database.policies.player_positions.sql")
                ?? throw new InvalidOperationException("Missing resource database.policies.player_positions.sql.");
            using var reader = new StreamReader(stream);
            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.DropTable(
                name: "player_positions");
        }
    }
}
