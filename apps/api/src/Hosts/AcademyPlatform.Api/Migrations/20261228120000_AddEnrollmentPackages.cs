using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-04.02: <c>enrollment_packages</c> and <c>package_items</c> with RLS (OWNER, ADMIN and STAFF read; OWNER and ADMIN write).
    /// A package is a catalog: soft deleted, so <c>app_api</c> has no DELETE on it; its items are a pure relation and are deleted for real.
    /// </summary>
    public partial class AddEnrollmentPackages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.CreateTable(
                name: "enrollment_packages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_enrollment_packages", x => x.id);
                    table.UniqueConstraint("ak_enrollment_packages_tenant_id_id", x => new { x.tenant_id, x.id });
                    table.CheckConstraint("ck_enrollment_packages_valid_to", "valid_to >= valid_from");
                });

            migrationBuilder.CreateTable(
                name: "package_items",
                columns: table => new
                {
                    package_id = table.Column<Guid>(type: "uuid", nullable: false),
                    concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    price = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    promo_months = table.Column<short>(type: "smallint", nullable: true),
                    quantity = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_package_items", x => new { x.package_id, x.concept_id });
                    table.CheckConstraint("ck_package_items_price", "price >= 0");
                    table.CheckConstraint("ck_package_items_promo_months", "promo_months > 0");
                    table.CheckConstraint("ck_package_items_quantity", "quantity > 0");
                    table.ForeignKey(
                        name: "fk_package_items_billing_concepts_tenant_id_concept_id",
                        columns: x => new { x.tenant_id, x.concept_id },
                        principalTable: "billing_concepts",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_package_items_enrollment_packages_tenant_id_package_id",
                        columns: x => new { x.tenant_id, x.package_id },
                        principalTable: "enrollment_packages",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_package_items_tenant_id_concept_id",
                table: "package_items",
                columns: new[] { "tenant_id", "concept_id" });

            migrationBuilder.CreateIndex(
                name: "ix_package_items_tenant_id_package_id",
                table: "package_items",
                columns: new[] { "tenant_id", "package_id" });

            foreach (string table in new[] { "enrollment_packages", "package_items" })
            {
                migrationBuilder.Sql($"alter table public.{table} add constraint fk_{table}_tenants_tenant_id foreign key (tenant_id) references public.tenants (id);");
            }

            // FKs to auth.users (Supabase schema, outside the EF model).
            foreach ((string table, string column) in new[]
            {
                ("enrollment_packages", "created_by"), ("enrollment_packages", "updated_by"), ("enrollment_packages", "deleted_by"),
                ("package_items", "created_by"), ("package_items", "updated_by"),
            })
            {
                migrationBuilder.Sql($"alter table public.{table} add constraint fk_{table}_users_{column} foreign key ({column}) references auth.users (id) on delete set null;");
            }

            // B1 and B5.
            foreach ((string table, string privileges) in new[] { ("enrollment_packages", "select, insert, update"), ("package_items", "select, insert, update, delete") })
            {
                migrationBuilder.Sql($"alter table public.{table} enable row level security;");
                migrationBuilder.Sql($"revoke all on table public.{table} from anon, authenticated;");
                migrationBuilder.Sql($"grant {privileges} on table public.{table} to app_api;");
                using var stream = typeof(AddEnrollmentPackages).Assembly.GetManifestResourceStream($"database.policies.{table}.sql")
                    ?? throw new InvalidOperationException($"Missing resource database.policies.{table}.sql.");
                using var reader = new StreamReader(stream);
                migrationBuilder.Sql(reader.ReadToEnd());
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.DropTable(
                name: "package_items");

            migrationBuilder.DropTable(
                name: "enrollment_packages");
        }
    }
}
