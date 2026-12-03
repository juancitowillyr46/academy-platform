using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>HU-01.05: <c>tenant_member_identities</c>, trigger <c>guard_tenant_member</c> and only OWNER updates memberships. No model changes.</summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261213120000_AddMemberManagement")]
    public partial class AddMemberManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            foreach (string name in new[] { "functions.tenant_member_identities", "functions.guard_tenant_member", "policies.tenant_members" })
            {
                using var stream = typeof(AddMemberManagement).Assembly.GetManifestResourceStream($"database.{name}.sql")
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
                drop policy if exists tenant_members_update on public.tenant_members;
                create policy tenant_members_update on public.tenant_members for update to app_api
                  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and (public.has_role(tenant_id, array['OWNER']) or (public.has_role(tenant_id, array['ADMIN']) and role <> 'OWNER')))
                  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and (public.has_role(tenant_id, array['OWNER']) or (public.has_role(tenant_id, array['ADMIN']) and role <> 'OWNER')));
                drop trigger if exists guard_tenant_member on public.tenant_members;
                drop function if exists public.guard_tenant_member();
                drop function if exists public.tenant_member_identities(uuid[]);
                """);
        }
    }
}
