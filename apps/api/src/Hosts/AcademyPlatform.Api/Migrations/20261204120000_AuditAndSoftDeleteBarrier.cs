using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-00.10: barrera en la base contra borrados físicos. <c>app_api</c> no tiene <c>DELETE</c> en ninguna tabla (borrado lógico, financieras y legales);
    /// una tabla de relación pura lo recibirá con un <c>grant delete</c> en la migración de su propia historia. Sin cambios de tablas.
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
            // Sin reversa: volver a conceder DELETE a app_api reabriría el borrado físico (ADR 0023) y la migración no sabe qué tablas lo tenían antes.
            // Una tabla de relación pura recibe su "grant delete" en la migración de su propia historia.
        }
    }
}
