using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-00.10: <c>tenant_members</c>, <c>tenant_invitations</c>, <c>tenant_legal_profiles</c> and <c>tenant_branding</c> become <c>ITenantEntity</c>:
    /// their <c>TenantId</c> is a concurrency token. Only the model (the snapshot) changes; the schema does not, so Up/Down are empty
    /// (EF fails to migrate when the snapshot does not match the model).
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
