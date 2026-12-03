using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-01.09: function <c>renew_owner_invitation</c>. No model changes.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261211120000_AddRenewOwnerInvitation")]
    public partial class AddRenewOwnerInvitation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            using var stream = typeof(AddRenewOwnerInvitation).Assembly.GetManifestResourceStream("database.functions.renew_owner_invitation.sql")
                ?? throw new InvalidOperationException("Missing resource database.functions.renew_owner_invitation.sql.");
            using var reader = new StreamReader(stream);
            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("drop function if exists public.renew_owner_invitation(uuid, text, text);");
        }
    }
}
