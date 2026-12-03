using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-01.04: function <c>accept_invitation</c>. No model changes.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261212120000_AddAcceptInvitation")]
    public partial class AddAcceptInvitation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            using var stream = typeof(AddAcceptInvitation).Assembly.GetManifestResourceStream("database.functions.accept_invitation.sql")
                ?? throw new InvalidOperationException("Missing resource database.functions.accept_invitation.sql.");
            using var reader = new StreamReader(stream);
            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("drop function if exists public.accept_invitation(text, uuid, text);");
        }
    }
}
