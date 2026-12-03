using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-01.03: one pending invitation per email and academy, and <c>member_status_by_email</c>. Fails if duplicates already exist.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261210120000_AddInvitationRules")]
    public partial class AddInvitationRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.CreateIndex(
                name: "ix_tenant_invitations_tenant_id_email",
                table: "tenant_invitations",
                columns: new[] { "tenant_id", "email" },
                unique: true,
                filter: "accepted_at is null and revoked_at is null and role <> 'OWNER'");

            using var stream = typeof(AddInvitationRules).Assembly.GetManifestResourceStream("database.functions.member_status_by_email.sql")
                ?? throw new InvalidOperationException("Missing resource database.functions.member_status_by_email.sql.");
            using var reader = new StreamReader(stream);
            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("drop function if exists public.member_status_by_email(text);");
            migrationBuilder.DropIndex(name: "ix_tenant_invitations_tenant_id_email", table: "tenant_invitations");
        }
    }
}
