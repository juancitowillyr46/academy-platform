using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-04.01: <c>billing_concepts</c>, the catalog of what the academy charges, with RLS (OWNER, ADMIN and STAFF read; OWNER and ADMIN write).
    /// A catalog: soft deleted, so <c>app_api</c> has no DELETE.
    /// </summary>
    public partial class AddBillingConcepts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.CreateTable(
                name: "billing_concepts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    category = table.Column<string>(type: "text", nullable: false),
                    billing_period = table.Column<string>(type: "text", nullable: false),
                    default_price = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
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
                    table.PrimaryKey("pk_billing_concepts", x => x.id);
                    table.UniqueConstraint("ak_billing_concepts_tenant_id_id", x => new { x.tenant_id, x.id });
                    table.CheckConstraint("ck_billing_concepts_billing_period", "billing_period in ('MONTHLY', 'ONCE')");
                    table.CheckConstraint("ck_billing_concepts_category", "category in ('MONTHLY_FEE', 'ENROLLMENT_FEE', 'UNIFORM', 'TOURNAMENT', 'OTHER')");
                    table.CheckConstraint("ck_billing_concepts_default_price", "default_price >= 0");
                });

            migrationBuilder.CreateIndex(
                name: "ix_billing_concepts_tenant_id_code",
                table: "billing_concepts",
                columns: new[] { "tenant_id", "code" },
                unique: true,
                filter: "deleted_at is null");

            migrationBuilder.Sql("alter table public.billing_concepts add constraint fk_billing_concepts_tenants_tenant_id foreign key (tenant_id) references public.tenants (id);");

            // FKs to auth.users (Supabase schema, outside the EF model).
            foreach (string column in new[] { "created_by", "updated_by", "deleted_by" })
            {
                migrationBuilder.Sql($"alter table public.billing_concepts add constraint fk_billing_concepts_users_{column} foreign key ({column}) references auth.users (id) on delete set null;");
            }

            // B1 and B5.
            migrationBuilder.Sql("alter table public.billing_concepts enable row level security;");
            migrationBuilder.Sql("revoke all on table public.billing_concepts from anon, authenticated;");
            migrationBuilder.Sql("grant select, insert, update on table public.billing_concepts to app_api;");
            using var stream = typeof(AddBillingConcepts).Assembly.GetManifestResourceStream("database.policies.billing_concepts.sql")
                ?? throw new InvalidOperationException("Missing resource database.policies.billing_concepts.sql.");
            using var reader = new StreamReader(stream);
            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.DropTable(
                name: "billing_concepts");
        }
    }
}
