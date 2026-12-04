using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-02.08: function <c>normalize_search</c>. No model changes.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261217120000_AddNormalizeSearch")]
    public partial class AddNormalizeSearch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            using var stream = typeof(AddNormalizeSearch).Assembly.GetManifestResourceStream("database.functions.normalize_search.sql")
                ?? throw new InvalidOperationException("Missing resource database.functions.normalize_search.sql.");
            using var reader = new StreamReader(stream);
            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("drop function if exists public.normalize_search(text);");
        }
    }
}
