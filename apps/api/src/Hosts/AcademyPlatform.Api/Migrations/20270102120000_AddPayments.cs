using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-05.01: <c>payments</c>, <c>payment_allocations</c> and <c>receipt_counters</c> with RLS. Financial records: <c>app_api</c> has no
    /// DELETE on them, nor UPDATE on the allocations; the trigger <c>guard_payment</c> keeps a payment as it was registered. STAFF may
    /// now update <c>charges</c> (their status when paying), and <c>guard_charge</c> keeps it from voiding them.
    /// </summary>
    public partial class AddPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.AddUniqueConstraint(
                name: "ak_tenant_members_tenant_id_id",
                table: "tenant_members",
                columns: new[] { "tenant_id", "id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_charges_tenant_id_id",
                table: "charges",
                columns: new[] { "tenant_id", "id" });

            migrationBuilder.CreateTable(
                name: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payer_guardian_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    method = table.Column<string>(type: "text", nullable: false),
                    reference = table.Column<string>(type: "text", nullable: true),
                    paid_on = table.Column<DateOnly>(type: "date", nullable: false),
                    notes = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "text", nullable: false),
                    receipt_number = table.Column<int>(type: "integer", nullable: false),
                    registered_by_member_id = table.Column<Guid>(type: "uuid", nullable: false),
                    registered_by_name = table.Column<string>(type: "text", nullable: true),
                    pending_after = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    idempotency_key = table.Column<string>(type: "text", nullable: false),
                    request_hash = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payments", x => x.id);
                    table.UniqueConstraint("ak_payments_tenant_id_id", x => new { x.tenant_id, x.id });
                    table.CheckConstraint("ck_payments_amount", "amount > 0");
                    table.CheckConstraint("ck_payments_method", "method in ('CASH', 'TRANSFER', 'NEQUI', 'DAVIPLATA', 'CARD')");
                    table.CheckConstraint("ck_payments_pending_after", "pending_after >= 0");
                    table.CheckConstraint("ck_payments_receipt_number", "receipt_number > 0");
                    table.CheckConstraint("ck_payments_status", "status in ('CONFIRMED', 'REVERSED')");
                });

            migrationBuilder.CreateTable(
                name: "receipt_counters",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    last_number = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_receipt_counters", x => x.tenant_id);
                    table.CheckConstraint("ck_receipt_counters_last_number", "last_number > 0");
                });

            migrationBuilder.CreateTable(
                name: "payment_allocations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    charge_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    balance_after = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payment_allocations", x => x.id);
                    table.CheckConstraint("ck_payment_allocations_amount", "amount > 0");
                    table.CheckConstraint("ck_payment_allocations_balance_after", "balance_after >= 0");
                    table.ForeignKey(
                        name: "fk_payment_allocations_charges_tenant_id_charge_id",
                        columns: x => new { x.tenant_id, x.charge_id },
                        principalTable: "charges",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_payment_allocations_payments_tenant_id_payment_id",
                        columns: x => new { x.tenant_id, x.payment_id },
                        principalTable: "payments",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_payment_allocations_payment_id_charge_id",
                table: "payment_allocations",
                columns: new[] { "payment_id", "charge_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_payment_allocations_tenant_id_charge_id",
                table: "payment_allocations",
                columns: new[] { "tenant_id", "charge_id" });

            migrationBuilder.CreateIndex(
                name: "ix_payment_allocations_tenant_id_payment_id",
                table: "payment_allocations",
                columns: new[] { "tenant_id", "payment_id" });

            migrationBuilder.CreateIndex(
                name: "ix_payments_tenant_id_idempotency_key",
                table: "payments",
                columns: new[] { "tenant_id", "idempotency_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_payments_tenant_id_paid_on",
                table: "payments",
                columns: new[] { "tenant_id", "paid_on" });

            migrationBuilder.CreateIndex(
                name: "ix_payments_tenant_id_payer_guardian_id",
                table: "payments",
                columns: new[] { "tenant_id", "payer_guardian_id" });

            migrationBuilder.CreateIndex(
                name: "ix_payments_tenant_id_receipt_number",
                table: "payments",
                columns: new[] { "tenant_id", "receipt_number" },
                unique: true);

            string[] tables = ["payments", "payment_allocations", "receipt_counters"];
            foreach (string table in tables)
            {
                migrationBuilder.Sql($"alter table public.{table} add constraint fk_{table}_tenants_tenant_id foreign key (tenant_id) references public.tenants (id);");

                // FKs to auth.users (Supabase schema, outside the EF model).
                foreach (string column in new[] { "created_by", "updated_by" })
                {
                    migrationBuilder.Sql($"alter table public.{table} add constraint fk_{table}_users_{column} foreign key ({column}) references auth.users (id) on delete set null;");
                }
            }

            // FKs to People's and Tenancy's tables: Billing does not see their entities.
            migrationBuilder.Sql("alter table public.payments add constraint fk_payments_guardians_tenant_id_payer_guardian_id foreign key (tenant_id, payer_guardian_id) references public.guardians (tenant_id, person_id);");
            migrationBuilder.Sql("alter table public.payments add constraint fk_payments_tenant_members_tenant_id_registered_by_member_id foreign key (tenant_id, registered_by_member_id) references public.tenant_members (tenant_id, id);");

            // B1 and B5. Allocations are never updated.
            foreach (string table in tables)
            {
                migrationBuilder.Sql($"alter table public.{table} enable row level security;");
                migrationBuilder.Sql($"revoke all on table public.{table} from anon, authenticated;");
                migrationBuilder.Sql($"grant select, insert, update on table public.{table} to app_api;");
            }

            // The default privileges of app_api grant UPDATE on every new table (database/roles/app_api.sql revokes it again).
            migrationBuilder.Sql("revoke update on table public.payment_allocations from app_api;");

            foreach (string name in new[]
            {
                "policies.payments", "policies.payment_allocations", "policies.receipt_counters", "policies.charges",
                "functions.guard_payment", "functions.guard_charge",
            })
            {
                migrationBuilder.Sql(Resource(name));
            }
        }

        private static string Resource(string name)
        {
            using var stream = typeof(AddPayments).Assembly.GetManifestResourceStream($"database.{name}.sql")
                ?? throw new InvalidOperationException($"Missing resource database.{name}.sql.");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.DropTable(
                name: "payment_allocations");

            migrationBuilder.DropTable(
                name: "receipt_counters");

            migrationBuilder.DropTable(
                name: "payments");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_tenant_members_tenant_id_id",
                table: "tenant_members");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_charges_tenant_id_id",
                table: "charges");
            migrationBuilder.Sql("drop function if exists public.guard_payment();");

            // Back to HU-04.03: only OWNER and ADMIN update charges, and guard_charge without the VOID rule.
            migrationBuilder.Sql("""
                drop policy if exists charges_update on public.charges;
                create policy charges_update on public.charges for update to app_api
                  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']))
                  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));
                """);
            migrationBuilder.Sql("""
                create or replace function public.guard_charge()
                returns trigger
                language plpgsql
                volatile
                set search_path = ''
                as $$
                begin
                  if (new.id, new.tenant_id, new.enrollment_id, new.enrollment_item_id, new.player_id, new.concept_id, new.responsible_guardian_id,
                      new.description, new.period, new.amount, new.due_date, new.created_at)
                     is distinct from
                     (old.id, old.tenant_id, old.enrollment_id, old.enrollment_item_id, old.player_id, old.concept_id, old.responsible_guardian_id,
                      old.description, old.period, old.amount, old.due_date, old.created_at) then
                    raise exception 'A charge only admits a change of status and void reason.' using errcode = 'AP005';
                  end if;

                  return new;
                end
                $$;
                """);
        }
    }
}
