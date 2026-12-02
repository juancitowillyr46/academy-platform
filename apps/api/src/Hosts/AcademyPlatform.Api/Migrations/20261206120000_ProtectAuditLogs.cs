using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-00.10: <c>audit_logs</c> es inmutable también en la base. <c>app_api</c> solo inserta y lee (no hay política de update/delete y ahora tampoco privilegio).
    /// <c>database/roles/app_api.sql</c> repite el revoke porque se ejecuta DESPUÉS de las migraciones con un grant general. Sin cambios de modelo.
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
            // Sin reversa: volver a conceder UPDATE reabriría la mutación del historial (ADR 0023).
        }
    }
}
