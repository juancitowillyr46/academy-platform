using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-01.07: trigger <c>guard_tenant_legal_profile</c>; OWNER and ADMIN read the legal profile and only OWNER writes it. No model changes.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261214120000_AddLegalProfileRules")]
    public partial class AddLegalProfileRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            foreach (string name in new[] { "functions.guard_tenant_legal_profile", "policies.tenant_legal_profiles" })
            {
                using var stream = typeof(AddLegalProfileRules).Assembly.GetManifestResourceStream($"database.{name}.sql")
                    ?? throw new InvalidOperationException($"Missing resource database.{name}.sql.");
                using var reader = new StreamReader(stream);
                migrationBuilder.Sql(reader.ReadToEnd());
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("""
                drop policy if exists tenant_legal_profiles_select on public.tenant_legal_profiles;
                create policy tenant_legal_profiles_select on public.tenant_legal_profiles for select to app_api
                  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.is_member(tenant_id));
                drop policy if exists tenant_legal_profiles_insert on public.tenant_legal_profiles;
                create policy tenant_legal_profiles_insert on public.tenant_legal_profiles for insert to app_api
                  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));
                drop policy if exists tenant_legal_profiles_update on public.tenant_legal_profiles;
                create policy tenant_legal_profiles_update on public.tenant_legal_profiles for update to app_api
                  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']))
                  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));
                drop trigger if exists guard_tenant_legal_profile on public.tenant_legal_profiles;
                drop function if exists public.guard_tenant_legal_profile();
                """);
        }
    }
}
