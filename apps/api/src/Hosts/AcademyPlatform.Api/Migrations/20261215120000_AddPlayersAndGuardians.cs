using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-02.01: <c>people</c>, <c>players</c>, <c>guardians</c> and <c>guardian_links</c> with RLS, and the foreign key of <c>tenant_members.person_id</c>.</summary>
    public partial class AddPlayersAndGuardians : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.CreateTable(
                name: "people",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    first_name = table.Column<string>(type: "text", nullable: false),
                    last_name = table.Column<string>(type: "text", nullable: false),
                    birth_date = table.Column<DateOnly>(type: "date", nullable: true),
                    document_type = table.Column<string>(type: "text", nullable: true),
                    document_number = table.Column<string>(type: "text", nullable: true),
                    phone = table.Column<string>(type: "text", nullable: true),
                    email = table.Column<string>(type: "text", nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    anonymized_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_people", x => x.id);
                    table.UniqueConstraint("ak_person_tenant_id_id", x => new { x.tenant_id, x.id });
                    table.CheckConstraint("ck_people_document_type", "document_type in ('CC', 'TI', 'RC', 'CE', 'PA')");
                });

            migrationBuilder.CreateTable(
                name: "guardians",
                columns: table => new
                {
                    person_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    invoice_name = table.Column<string>(type: "text", nullable: true),
                    invoice_document_type = table.Column<string>(type: "text", nullable: true),
                    invoice_document_number = table.Column<string>(type: "text", nullable: true),
                    invoice_email = table.Column<string>(type: "text", nullable: true),
                    address = table.Column<string>(type: "text", nullable: true),
                    city_code = table.Column<string>(type: "text", nullable: true),
                    notify_channel = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_guardians", x => x.person_id);
                    table.UniqueConstraint("ak_guardians_tenant_id_person_id", x => new { x.tenant_id, x.person_id });
                    table.CheckConstraint("ck_guardians_invoice_document_type", "invoice_document_type in ('CC', 'NIT', 'CE')");
                    table.CheckConstraint("ck_guardians_notify_channel", "notify_channel in ('WHATSAPP', 'EMAIL')");
                    table.ForeignKey(
                        name: "fk_guardians_person_tenant_id_person_id",
                        columns: x => new { x.tenant_id, x.person_id },
                        principalTable: "people",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "players",
                columns: table => new
                {
                    person_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dominant_foot = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "text", nullable: false),
                    joined_at = table.Column<DateOnly>(type: "date", nullable: false),
                    attributes = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_players", x => x.person_id);
                    table.UniqueConstraint("ak_player_tenant_id_person_id", x => new { x.tenant_id, x.person_id });
                    table.CheckConstraint("ck_players_dominant_foot", "dominant_foot in ('RIGHT', 'LEFT', 'BOTH')");
                    table.CheckConstraint("ck_players_status", "status in ('ACTIVE', 'INACTIVE', 'GRADUATED')");
                    table.ForeignKey(
                        name: "fk_players_people_tenant_id_person_id",
                        columns: x => new { x.tenant_id, x.person_id },
                        principalTable: "people",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "guardian_links",
                columns: table => new
                {
                    guardian_id = table.Column<Guid>(type: "uuid", nullable: false),
                    player_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    relationship = table.Column<string>(type: "text", nullable: false),
                    is_primary = table.Column<bool>(type: "boolean", nullable: false),
                    receives_notifications = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_emergency_contact = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_guardian_links", x => new { x.guardian_id, x.player_id });
                    table.CheckConstraint("ck_guardian_links_relationship", "relationship in ('MOTHER', 'FATHER', 'GRANDPARENT', 'UNCLE_AUNT', 'SELF', 'OTHER')");
                    table.ForeignKey(
                        name: "fk_guardian_links_guardians_tenant_id_guardian_id",
                        columns: x => new { x.tenant_id, x.guardian_id },
                        principalTable: "guardians",
                        principalColumns: new[] { "tenant_id", "person_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_guardian_links_player_tenant_id_player_id",
                        columns: x => new { x.tenant_id, x.player_id },
                        principalTable: "players",
                        principalColumns: new[] { "tenant_id", "person_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_guardian_links_primary",
                table: "guardian_links",
                column: "player_id",
                unique: true,
                filter: "is_primary");

            migrationBuilder.CreateIndex(
                name: "ix_guardian_links_tenant_id_guardian_id",
                table: "guardian_links",
                columns: new[] { "tenant_id", "guardian_id" });

            migrationBuilder.CreateIndex(
                name: "ix_guardian_links_tenant_id_player_id",
                table: "guardian_links",
                columns: new[] { "tenant_id", "player_id" });

            migrationBuilder.CreateIndex(
                name: "ix_people_tenant_id_document_type_document_number",
                table: "people",
                columns: new[] { "tenant_id", "document_type", "document_number" },
                unique: true,
                filter: "deleted_at is null");

            string[] tables = ["people", "players", "guardians", "guardian_links"];
            foreach (string table in tables)
            {
                migrationBuilder.Sql($"alter table public.{table} add constraint fk_{table}_tenants_tenant_id foreign key (tenant_id) references public.tenants (id);");

                // FKs to auth.users (Supabase schema, outside the EF model).
                string[] authors = table == "guardian_links" ? ["created_by", "updated_by"] : ["created_by", "updated_by", "deleted_by"];
                foreach (string column in authors)
                {
                    migrationBuilder.Sql($"alter table public.{table} add constraint fk_{table}_users_{column} foreign key ({column}) references auth.users (id) on delete set null;");
                }

                // B1 and B5.
                migrationBuilder.Sql($"alter table public.{table} enable row level security;");
                migrationBuilder.Sql($"revoke all on table public.{table} from anon, authenticated;");
                migrationBuilder.Sql(Read($"database.policies.{table}.sql"));
            }

            migrationBuilder.Sql("alter table public.people add constraint fk_people_users_user_id foreign key (user_id) references auth.users (id);");
            migrationBuilder.Sql("alter table public.tenant_members add constraint fk_tenant_members_people_person_id foreign key (tenant_id, person_id) references public.people (tenant_id, id);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("alter table public.tenant_members drop constraint fk_tenant_members_people_person_id;");
            migrationBuilder.DropTable(
                name: "guardian_links");

            migrationBuilder.DropTable(
                name: "guardians");

            migrationBuilder.DropTable(
                name: "players");

            migrationBuilder.DropTable(
                name: "people");
        }

        private static string Read(string name)
        {
            using var stream = typeof(AddPlayersAndGuardians).Assembly.GetManifestResourceStream(name)
                ?? throw new InvalidOperationException($"Missing resource {name}.");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
