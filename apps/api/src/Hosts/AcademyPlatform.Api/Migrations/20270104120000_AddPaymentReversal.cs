using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-05.04: who, when and why reversed a payment; the trigger <c>guard_payment</c> demands them.</summary>
    public partial class AddPaymentReversal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "reversal_reason",
                table: "payments",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "reversed_at",
                table: "payments",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "reversed_by_member_id",
                table: "payments",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "reversed_by_name",
                table: "payments",
                type: "text",
                nullable: true);

            AddForeignKeyToTheMemberWhoReversed(migrationBuilder);
            migrationBuilder.Sql(Resource("functions.guard_payment"));
        }

        private static void AddForeignKeyToTheMemberWhoReversed(MigrationBuilder migrationBuilder) =>
            migrationBuilder.Sql("alter table public.payments add constraint fk_payments_tenant_members_tenant_id_reversed_by_member_id foreign key (tenant_id, reversed_by_member_id) references public.tenant_members (tenant_id, id);");

        private static string Resource(string name)
        {
            using var stream = typeof(AddPaymentReversal).Assembly.GetManifestResourceStream($"database.{name}.sql")
                ?? throw new InvalidOperationException($"Missing resource database.{name}.sql.");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            RestoreGuardPaymentWithoutReversalColumns(migrationBuilder);

            migrationBuilder.DropColumn(
                name: "reversal_reason",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "reversed_at",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "reversed_by_member_id",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "reversed_by_name",
                table: "payments");
        }

        private static void RestoreGuardPaymentWithoutReversalColumns(MigrationBuilder migrationBuilder) =>
            migrationBuilder.Sql("""
                create or replace function public.guard_payment()
                returns trigger
                language plpgsql
                volatile
                set search_path = ''
                as $$
                begin
                  if (new.id, new.tenant_id, new.payer_guardian_id, new.amount, new.method, new.reference, new.paid_on, new.notes, new.receipt_number,
                      new.registered_by_member_id, new.registered_by_name, new.pending_after, new.idempotency_key, new.request_hash, new.created_at)
                     is distinct from
                     (old.id, old.tenant_id, old.payer_guardian_id, old.amount, old.method, old.reference, old.paid_on, old.notes, old.receipt_number,
                      old.registered_by_member_id, old.registered_by_name, old.pending_after, old.idempotency_key, old.request_hash, old.created_at)
                     or (new.status is distinct from old.status and (old.status, new.status) is distinct from ('CONFIRMED', 'REVERSED')) then
                    raise exception 'A payment only admits being reversed.' using errcode = 'AP007';
                  end if;

                  return new;
                end
                $$;
                """);
    }
}
