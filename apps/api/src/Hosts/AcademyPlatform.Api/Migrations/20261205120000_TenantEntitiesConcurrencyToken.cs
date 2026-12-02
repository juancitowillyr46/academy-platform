using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-00.10: <c>tenant_members</c>, <c>tenant_invitations</c>, <c>tenant_legal_profiles</c> y <c>tenant_branding</c> pasan a <c>ITenantEntity</c>:
    /// su <c>TenantId</c> es token de concurrencia. Solo cambia el modelo (la instantánea); no hay cambios de esquema, por eso Up/Down están vacíos
    /// (EF falla al migrar si la instantánea no coincide con el modelo).
    /// </summary>
    public partial class TenantEntitiesConcurrencyToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
