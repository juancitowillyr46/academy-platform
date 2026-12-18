using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-05.02: the view <c>v_charge_balances</c> and the index for what is overdue. No data changes.</summary>
    public partial class AddChargeBalances : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_charges_tenant_id_due_date",
                table: "charges",
                columns: new[] { "tenant_id", "due_date" });

            migrationBuilder.Sql(Resource("views.v_charge_balances"));

            // B1: a view has its own privileges, apart from those of its tables.
            migrationBuilder.Sql("revoke all on table public.v_charge_balances from anon, authenticated;");
            migrationBuilder.Sql("grant select on table public.v_charge_balances to app_api;");
        }

        private static string Resource(string name)
        {
            using var stream = typeof(AddChargeBalances).Assembly.GetManifestResourceStream($"database.{name}.sql")
                ?? throw new InvalidOperationException($"Missing resource database.{name}.sql.");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("drop view if exists public.v_charge_balances;");

            migrationBuilder.DropIndex(
                name: "ix_charges_tenant_id_due_date",
                table: "charges");
        }
    }
}
