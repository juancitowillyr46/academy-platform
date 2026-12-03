using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-00.10: database barrier against physical deletes. <c>app_api</c> has no <c>DELETE</c> on any table (soft delete, financial and legal);
    /// a pure join table will get it through a <c>grant delete</c> in its own story's migration. No table changes.
    /// </summary>
    public partial class AuditAndSoftDeleteBarrier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("revoke delete on all tables in schema public from app_api;");
            migrationBuilder.Sql("alter default privileges in schema public revoke delete on tables from app_api;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Not reversed: granting DELETE back to app_api would reopen physical deletes (ADR 0023), and the migration does not know which tables had it.
            // A pure join table gets its "grant delete" in its own story's migration.
        }
    }
}
