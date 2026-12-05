using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-01.12: function <c>preview_invitation</c>; <c>accept_invitation</c> also creates the profile. No model changes.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261222120000_AddJoinWithInvitation")]
    public partial class AddJoinWithInvitation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql(Read("preview_invitation"));
            migrationBuilder.Sql(Read("accept_invitation"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);

            // accept_invitation keeps its new version: it only adds the profile.
            migrationBuilder.Sql("drop function if exists public.preview_invitation(text);");
        }

        private static string Read(string function)
        {
            string name = $"database.functions.{function}.sql";
            using var stream = typeof(AddJoinWithInvitation).Assembly.GetManifestResourceStream(name)
                ?? throw new InvalidOperationException($"Missing resource {name}.");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
