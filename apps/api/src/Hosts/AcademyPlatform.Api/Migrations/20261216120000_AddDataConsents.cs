using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-02.02: <c>data_consents</c> with RLS and the trigger <c>guard_data_consent</c>.</summary>
    public partial class AddDataConsents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.CreateTable(
                name: "data_consents",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subject_person_id = table.Column<Guid>(type: "uuid", nullable: false),
                    granted_by_person_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purpose = table.Column<string>(type: "text", nullable: false),
                    policy_version = table.Column<string>(type: "text", nullable: false),
                    channel = table.Column<string>(type: "text", nullable: false),
                    evidence_path = table.Column<string>(type: "text", nullable: true),
                    granted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_data_consents", x => x.id);
                    table.CheckConstraint("ck_data_consents_channel", "channel in ('APP', 'PAPER', 'WHATSAPP')");
                    table.CheckConstraint("ck_data_consents_purpose", "purpose in ('GENERAL', 'HEALTH', 'IMAGES')");
                    table.ForeignKey(
                        name: "fk_data_consents_person_tenant_id_granted_by_person_id",
                        columns: x => new { x.tenant_id, x.granted_by_person_id },
                        principalTable: "people",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_data_consents_person_tenant_id_subject_person_id",
                        columns: x => new { x.tenant_id, x.subject_person_id },
                        principalTable: "people",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_data_consents_active",
                table: "data_consents",
                columns: new[] { "tenant_id", "subject_person_id", "granted_by_person_id", "purpose", "policy_version" },
                unique: true,
                filter: "revoked_at is null");

            migrationBuilder.CreateIndex(
                name: "ix_data_consents_tenant_id_granted_by_person_id",
                table: "data_consents",
                columns: new[] { "tenant_id", "granted_by_person_id" });

            migrationBuilder.Sql("alter table public.data_consents add constraint fk_data_consents_tenants_tenant_id foreign key (tenant_id) references public.tenants (id);");

            // FKs to auth.users (Supabase schema, outside the EF model).
            foreach (string column in new[] { "created_by", "updated_by" })
            {
                migrationBuilder.Sql($"alter table public.data_consents add constraint fk_data_consents_users_{column} foreign key ({column}) references auth.users (id) on delete set null;");
            }

            // B1 and B5.
            migrationBuilder.Sql("alter table public.data_consents enable row level security;");
            migrationBuilder.Sql("revoke all on table public.data_consents from anon, authenticated;");
            foreach (string name in new[] { "policies.data_consents", "functions.guard_data_consent" })
            {
                using var stream = typeof(AddDataConsents).Assembly.GetManifestResourceStream($"database.{name}.sql")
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
                name: "data_consents");
            migrationBuilder.Sql("drop function if exists public.guard_data_consent();");
        }
    }
}
