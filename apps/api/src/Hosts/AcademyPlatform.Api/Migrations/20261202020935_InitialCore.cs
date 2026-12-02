using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tenants",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    slug = table.Column<string>(type: "text", nullable: false),
                    business_type = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    suspended_reason = table.Column<string>(type: "text", nullable: true),
                    timezone = table.Column<string>(type: "text", nullable: false, defaultValue: "America/Bogota"),
                    currency = table.Column<string>(type: "text", nullable: false, defaultValue: "COP"),
                    settings = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenants", x => x.id);
                    table.CheckConstraint("ck_tenants_business_type", "business_type in ('ACADEMY', 'GYM', 'DAYCARE', 'OTHER')");
                    table.CheckConstraint("ck_tenants_slug", "slug ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
                    table.CheckConstraint("ck_tenants_status", "status in ('ACTIVE', 'SUSPENDED')");
                });

            migrationBuilder.CreateTable(
                name: "audit_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    actor_type = table.Column<string>(type: "text", nullable: false),
                    action = table.Column<string>(type: "text", nullable: false),
                    entity = table.Column<string>(type: "text", nullable: false),
                    entity_id = table.Column<Guid>(type: "uuid", nullable: true),
                    changes = table.Column<string>(type: "jsonb", nullable: true),
                    request_id = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_audit_logs", x => x.id);
                    table.CheckConstraint("ck_audit_logs_action", "action in ('CREATE', 'UPDATE', 'DELETE', 'RESTORE', 'LOGIN', 'INVITE')");
                    table.CheckConstraint("ck_audit_logs_actor_type", "actor_type in ('USER', 'SYSTEM')");
                    table.ForeignKey(
                        name: "fk_audit_logs_tenant_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "profiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    full_name = table.Column<string>(type: "text", nullable: false),
                    phone = table.Column<string>(type: "text", nullable: true),
                    avatar_path = table.Column<string>(type: "text", nullable: true),
                    last_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_profiles", x => x.id);
                    table.ForeignKey(
                        name: "fk_profiles_tenant_last_tenant_id",
                        column: x => x.last_tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "tenant_branding",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    display_name = table.Column<string>(type: "text", nullable: false),
                    logo_path = table.Column<string>(type: "text", nullable: true),
                    icon_path = table.Column<string>(type: "text", nullable: true),
                    primary_color = table.Column<string>(type: "text", nullable: true),
                    secondary_color = table.Column<string>(type: "text", nullable: true),
                    custom_domain = table.Column<string>(type: "text", nullable: true),
                    custom_domain_verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    email_sender_name = table.Column<string>(type: "text", nullable: true),
                    reply_to_email = table.Column<string>(type: "text", nullable: true),
                    whatsapp_number = table.Column<string>(type: "text", nullable: true),
                    receipt_footer = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_branding", x => x.tenant_id);
                    table.CheckConstraint("ck_tenant_branding_primary_color", "primary_color ~ '^#[0-9A-Fa-f]{6}$'");
                    table.CheckConstraint("ck_tenant_branding_secondary_color", "secondary_color ~ '^#[0-9A-Fa-f]{6}$'");
                    table.ForeignKey(
                        name: "fk_tenant_branding_tenant_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tenant_invitations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<string>(type: "text", nullable: false),
                    token_hash = table.Column<string>(type: "text", nullable: false),
                    invited_by = table.Column<Guid>(type: "uuid", nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    accepted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_invitations", x => x.id);
                    table.CheckConstraint("ck_tenant_invitations_email", "email = lower(email)");
                    table.CheckConstraint("ck_tenant_invitations_role", "role in ('ADMIN', 'STAFF', 'VIEWER')");
                    table.ForeignKey(
                        name: "fk_tenant_invitations_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tenant_legal_profiles",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    legal_name = table.Column<string>(type: "text", nullable: false),
                    tax_id_type = table.Column<string>(type: "text", nullable: false),
                    tax_id = table.Column<string>(type: "text", nullable: false),
                    tax_id_dv = table.Column<string>(type: "text", nullable: true),
                    tax_regime = table.Column<string>(type: "text", nullable: false),
                    address = table.Column<string>(type: "text", nullable: false),
                    city_code = table.Column<string>(type: "text", nullable: false),
                    phone = table.Column<string>(type: "text", nullable: true),
                    email = table.Column<string>(type: "text", nullable: false),
                    data_policy_version = table.Column<string>(type: "text", nullable: true),
                    dpa_accepted_version = table.Column<string>(type: "text", nullable: true),
                    dpa_accepted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    invoicing_provider = table.Column<string>(type: "text", nullable: true),
                    invoicing_credentials_ref = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_legal_profiles", x => x.tenant_id);
                    table.CheckConstraint("ck_tenant_legal_profiles_invoicing_provider", "invoicing_provider in ('ALEGRA', 'FACTUS', 'DATAICO')");
                    table.CheckConstraint("ck_tenant_legal_profiles_tax_id_type", "tax_id_type in ('NIT', 'CC')");
                    table.CheckConstraint("ck_tenant_legal_profiles_tax_regime", "tax_regime in ('VAT_RESPONSIBLE', 'NOT_VAT_RESPONSIBLE', 'SIMPLE_REGIME')");
                    table.ForeignKey(
                        name: "fk_tenant_legal_profiles_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tenant_members",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    person_id = table.Column<Guid>(type: "uuid", nullable: true),
                    role = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    joined_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_members", x => x.id);
                    table.CheckConstraint("ck_tenant_members_role", "role in ('OWNER', 'ADMIN', 'STAFF', 'VIEWER')");
                    table.CheckConstraint("ck_tenant_members_status", "status in ('ACTIVE', 'DISABLED')");
                    table.ForeignKey(
                        name: "fk_tenant_members_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_audit_logs_tenant_id_created_at",
                table: "audit_logs",
                columns: new[] { "tenant_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ix_profiles_last_tenant_id",
                table: "profiles",
                column: "last_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_branding_custom_domain",
                table: "tenant_branding",
                column: "custom_domain",
                unique: true,
                filter: "custom_domain is not null");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_invitations_tenant_id",
                table: "tenant_invitations",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_invitations_token_hash",
                table: "tenant_invitations",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tenant_members_tenant_id_user_id",
                table: "tenant_members",
                columns: new[] { "tenant_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tenant_members_user_id",
                table: "tenant_members",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenants_slug",
                table: "tenants",
                column: "slug",
                unique: true);

            // FK a auth.users (esquema de Supabase, fuera del modelo de EF).
            migrationBuilder.Sql("alter table public.profiles add constraint fk_profiles_users_id foreign key (id) references auth.users (id);");
            migrationBuilder.Sql("alter table public.tenant_members add constraint fk_tenant_members_users_user_id foreign key (user_id) references auth.users (id);");
            migrationBuilder.Sql("alter table public.tenant_invitations add constraint fk_tenant_invitations_users_invited_by foreign key (invited_by) references auth.users (id);");
            migrationBuilder.Sql("alter table public.audit_logs add constraint fk_audit_logs_users_user_id foreign key (user_id) references auth.users (id) on delete set null;");
            migrationBuilder.Sql("alter table public.profiles add constraint fk_profiles_users_created_by foreign key (created_by) references auth.users (id);");
            migrationBuilder.Sql("alter table public.profiles add constraint fk_profiles_users_updated_by foreign key (updated_by) references auth.users (id);");
            migrationBuilder.Sql("alter table public.tenants add constraint fk_tenants_users_created_by foreign key (created_by) references auth.users (id);");
            migrationBuilder.Sql("alter table public.tenants add constraint fk_tenants_users_updated_by foreign key (updated_by) references auth.users (id);");
            migrationBuilder.Sql("alter table public.tenant_members add constraint fk_tenant_members_users_created_by foreign key (created_by) references auth.users (id);");
            migrationBuilder.Sql("alter table public.tenant_members add constraint fk_tenant_members_users_updated_by foreign key (updated_by) references auth.users (id);");
            migrationBuilder.Sql("alter table public.tenant_invitations add constraint fk_tenant_invitations_users_created_by foreign key (created_by) references auth.users (id);");
            migrationBuilder.Sql("alter table public.tenant_invitations add constraint fk_tenant_invitations_users_updated_by foreign key (updated_by) references auth.users (id);");
            migrationBuilder.Sql("alter table public.tenant_branding add constraint fk_tenant_branding_users_created_by foreign key (created_by) references auth.users (id);");
            migrationBuilder.Sql("alter table public.tenant_branding add constraint fk_tenant_branding_users_updated_by foreign key (updated_by) references auth.users (id);");
            migrationBuilder.Sql("alter table public.tenant_legal_profiles add constraint fk_tenant_legal_profiles_users_created_by foreign key (created_by) references auth.users (id);");
            migrationBuilder.Sql("alter table public.tenant_legal_profiles add constraint fk_tenant_legal_profiles_users_updated_by foreign key (updated_by) references auth.users (id);");

            // RLS activada sin politicas: deny-all para app_api hasta HU-00.04.
            migrationBuilder.Sql("alter table public.profiles enable row level security;");
            migrationBuilder.Sql("alter table public.tenants enable row level security;");
            migrationBuilder.Sql("alter table public.tenant_members enable row level security;");
            migrationBuilder.Sql("alter table public.tenant_invitations enable row level security;");
            migrationBuilder.Sql("alter table public.audit_logs enable row level security;");
            migrationBuilder.Sql("alter table public.tenant_branding enable row level security;");
            migrationBuilder.Sql("alter table public.tenant_legal_profiles enable row level security;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "audit_logs");

            migrationBuilder.DropTable(
                name: "profiles");

            migrationBuilder.DropTable(
                name: "tenant_branding");

            migrationBuilder.DropTable(
                name: "tenant_invitations");

            migrationBuilder.DropTable(
                name: "tenant_legal_profiles");

            migrationBuilder.DropTable(
                name: "tenant_members");

            migrationBuilder.DropTable(
                name: "tenants");
        }
    }
}
