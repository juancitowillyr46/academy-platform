using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddGenderAndLeagueCard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "league_card_number",
                table: "players",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "gender",
                table: "people",
                type: "text",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_people_gender",
                table: "people",
                sql: "gender in ('FEMALE', 'MALE', 'UNDISCLOSED')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_people_gender",
                table: "people");

            migrationBuilder.DropColumn(
                name: "league_card_number",
                table: "players");

            migrationBuilder.DropColumn(
                name: "gender",
                table: "people");
        }
    }
}
