using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-04.03: <c>enrollments</c>, <c>enrollment_items</c> and <c>charges</c> with RLS. Financial records: <c>app_api</c> has no DELETE on them,
    /// and the trigger <c>guard_charge</c> keeps a charge as it was born.
    /// </summary>
    public partial class AddEnrollments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.CreateTable(
                name: "enrollments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    player_id = table.Column<Guid>(type: "uuid", nullable: false),
                    package_id = table.Column<Guid>(type: "uuid", nullable: true),
                    billing_day = table.Column<short>(type: "smallint", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_enrollments", x => x.id);
                    table.UniqueConstraint("ak_enrollments_tenant_id_id", x => new { x.tenant_id, x.id });
                    table.CheckConstraint("ck_enrollments_billing_day", "billing_day between 1 and 28");
                    table.CheckConstraint("ck_enrollments_status", "status in ('ACTIVE', 'PAUSED', 'ENDED')");
                    table.ForeignKey(
                        name: "fk_enrollments_enrollment_packages_tenant_id_package_id",
                        columns: x => new { x.tenant_id, x.package_id },
                        principalTable: "enrollment_packages",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "enrollment_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    enrollment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    price = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    regular_price = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    promo_until_period = table.Column<string>(type: "text", nullable: true),
                    discount_reason = table.Column<string>(type: "text", nullable: true),
                    start_period = table.Column<string>(type: "text", nullable: false),
                    end_period = table.Column<string>(type: "text", nullable: true),
                    voided_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_enrollment_items", x => x.id);
                    table.UniqueConstraint("ak_enrollment_items_tenant_id_id", x => new { x.tenant_id, x.id });
                    table.CheckConstraint("ck_enrollment_items_end_period", "end_period ~ '^[0-9]{4}-[0-9]{2}$'");
                    table.CheckConstraint("ck_enrollment_items_price", "price >= 0");
                    table.CheckConstraint("ck_enrollment_items_promo_until_period", "promo_until_period ~ '^[0-9]{4}-[0-9]{2}$'");
                    table.CheckConstraint("ck_enrollment_items_regular_price", "regular_price >= 0");
                    table.CheckConstraint("ck_enrollment_items_start_period", "start_period ~ '^[0-9]{4}-[0-9]{2}$'");
                    table.ForeignKey(
                        name: "fk_enrollment_items_billing_concepts_tenant_id_concept_id",
                        columns: x => new { x.tenant_id, x.concept_id },
                        principalTable: "billing_concepts",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_enrollment_items_enrollments_tenant_id_enrollment_id",
                        columns: x => new { x.tenant_id, x.enrollment_id },
                        principalTable: "enrollments",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "charges",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    enrollment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    enrollment_item_id = table.Column<Guid>(type: "uuid", nullable: true),
                    player_id = table.Column<Guid>(type: "uuid", nullable: true),
                    concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    responsible_guardian_id = table.Column<Guid>(type: "uuid", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    period = table.Column<string>(type: "text", nullable: true),
                    amount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    due_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    void_reason = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_charges", x => x.id);
                    table.CheckConstraint("ck_charges_amount", "amount >= 0");
                    table.CheckConstraint("ck_charges_period", "period ~ '^[0-9]{4}-[0-9]{2}$'");
                    table.CheckConstraint("ck_charges_status", "status in ('PENDING', 'PARTIAL', 'PAID', 'VOID')");
                    table.CheckConstraint("ck_charges_void_reason", "status <> 'VOID' or void_reason is not null");
                    table.ForeignKey(
                        name: "fk_charges_billing_concepts_tenant_id_concept_id",
                        columns: x => new { x.tenant_id, x.concept_id },
                        principalTable: "billing_concepts",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_charges_enrollment_items_tenant_id_enrollment_item_id",
                        columns: x => new { x.tenant_id, x.enrollment_item_id },
                        principalTable: "enrollment_items",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_charges_enrollments_tenant_id_enrollment_id",
                        columns: x => new { x.tenant_id, x.enrollment_id },
                        principalTable: "enrollments",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_charges_enrollment_item_id_period",
                table: "charges",
                columns: new[] { "enrollment_item_id", "period" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_charges_tenant_id_concept_id",
                table: "charges",
                columns: new[] { "tenant_id", "concept_id" });

            migrationBuilder.CreateIndex(
                name: "ix_charges_tenant_id_enrollment_id",
                table: "charges",
                columns: new[] { "tenant_id", "enrollment_id" });

            migrationBuilder.CreateIndex(
                name: "ix_charges_tenant_id_enrollment_item_id",
                table: "charges",
                columns: new[] { "tenant_id", "enrollment_item_id" });

            migrationBuilder.CreateIndex(
                name: "ix_charges_tenant_id_player_id",
                table: "charges",
                columns: new[] { "tenant_id", "player_id" });

            migrationBuilder.CreateIndex(
                name: "ix_charges_tenant_id_responsible_guardian_id",
                table: "charges",
                columns: new[] { "tenant_id", "responsible_guardian_id" });

            migrationBuilder.CreateIndex(
                name: "ix_enrollment_items_tenant_id_concept_id",
                table: "enrollment_items",
                columns: new[] { "tenant_id", "concept_id" });

            migrationBuilder.CreateIndex(
                name: "ix_enrollment_items_tenant_id_enrollment_id",
                table: "enrollment_items",
                columns: new[] { "tenant_id", "enrollment_id" });

            migrationBuilder.CreateIndex(
                name: "ix_enrollments_open",
                table: "enrollments",
                columns: new[] { "tenant_id", "player_id" },
                unique: true,
                filter: "status <> 'ENDED'");

            migrationBuilder.CreateIndex(
                name: "ix_enrollments_tenant_id_package_id",
                table: "enrollments",
                columns: new[] { "tenant_id", "package_id" });

            string[] tables = ["enrollments", "enrollment_items", "charges"];
            foreach (string table in tables)
            {
                migrationBuilder.Sql($"alter table public.{table} add constraint fk_{table}_tenants_tenant_id foreign key (tenant_id) references public.tenants (id);");

                // FKs to auth.users (Supabase schema, outside the EF model).
                foreach (string column in new[] { "created_by", "updated_by" })
                {
                    migrationBuilder.Sql($"alter table public.{table} add constraint fk_{table}_users_{column} foreign key ({column}) references auth.users (id) on delete set null;");
                }
            }

            // FKs to People's tables: Billing does not see its entities.
            foreach ((string table, string column, string target) in new[]
            {
                ("enrollments", "player_id", "players"), ("charges", "player_id", "players"), ("charges", "responsible_guardian_id", "guardians"),
            })
            {
                migrationBuilder.Sql($"alter table public.{table} add constraint fk_{table}_{target}_tenant_id_{column} foreign key (tenant_id, {column}) references public.{target} (tenant_id, person_id);");
            }

            // B1 and B5.
            foreach (string table in tables)
            {
                migrationBuilder.Sql($"alter table public.{table} enable row level security;");
                migrationBuilder.Sql($"revoke all on table public.{table} from anon, authenticated;");
                migrationBuilder.Sql($"grant select, insert, update on table public.{table} to app_api;");
            }

            foreach (string name in new[] { "policies.enrollments", "policies.enrollment_items", "policies.charges", "functions.guard_charge" })
            {
                using var stream = typeof(AddEnrollments).Assembly.GetManifestResourceStream($"database.{name}.sql")
                    ?? throw new InvalidOperationException($"Missing resource database.{name}.sql.");
                using var reader = new StreamReader(stream);
                migrationBuilder.Sql(reader.ReadToEnd());
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.DropTable(
                name: "charges");

            migrationBuilder.DropTable(
                name: "enrollment_items");

            migrationBuilder.DropTable(
                name: "enrollments");
            migrationBuilder.Sql("drop function if exists public.guard_charge();");
        }
    }
}
