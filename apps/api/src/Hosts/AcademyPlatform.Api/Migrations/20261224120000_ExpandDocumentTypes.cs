using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-02.13: documents of migrant families. <c>people.document_type</c> also accepts PPT, PEP and FOREIGN_ID; saved data does not change.
    /// Down fails while a person keeps one of the new types, so no document is lost silently.
    /// </summary>
    public partial class ExpandDocumentTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.DropCheckConstraint(name: "ck_people_document_type", table: "people");
            migrationBuilder.AddCheckConstraint(
                name: "ck_people_document_type",
                table: "people",
                sql: "document_type in ('CC', 'TI', 'RC', 'CE', 'PA', 'PPT', 'PEP', 'FOREIGN_ID')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.DropCheckConstraint(name: "ck_people_document_type", table: "people");
            migrationBuilder.AddCheckConstraint(
                name: "ck_people_document_type",
                table: "people",
                sql: "document_type in ('CC', 'TI', 'RC', 'CE', 'PA')");
        }
    }
}
