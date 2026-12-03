using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-00.10: <c>audit_logs</c> is immutable in the database too. <c>app_api</c> only inserts and reads (no update/delete policy, and now no privilege either).
    /// <c>database/roles/app_api.sql</c> repeats the revoke because it runs AFTER the migrations with a general grant. No model changes.
    /// </summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261206120000_ProtectAuditLogs")]
    public partial class ProtectAuditLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("revoke update, delete, truncate on table public.audit_logs from app_api;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Not reversed: granting UPDATE back would let the history be changed (ADR 0023).
        }
    }
}
