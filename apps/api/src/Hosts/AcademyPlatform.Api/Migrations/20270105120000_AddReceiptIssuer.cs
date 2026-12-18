using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-05.08: <c>receipt_issuer</c>. No model changes.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20270105120000_AddReceiptIssuer")]
    public partial class AddReceiptIssuer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            using var stream = typeof(AddReceiptIssuer).Assembly.GetManifestResourceStream("database.functions.receipt_issuer.sql")
                ?? throw new InvalidOperationException("Missing resource database.functions.receipt_issuer.sql.");
            using var reader = new StreamReader(stream);
            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("drop function if exists public.receipt_issuer();");
        }
    }
}
