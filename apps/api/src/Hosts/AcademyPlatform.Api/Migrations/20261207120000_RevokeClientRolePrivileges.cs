using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-00.10 (B1): by default Supabase grants every privilege on new <c>public</c> tables to <c>anon</c> and <c>authenticated</c>, and RLS does not stop
    /// <c>TRUNCATE</c> (an <c>app_api</c> using <c>set role authenticated</c> could empty <c>audit_logs</c>). They are revoked on existing tables and sequences and in the
    /// default privileges of each role creating objects in <c>public</c> that the migrator can alter; the rest (e.g. <c>supabase_admin</c>) raise a NOTICE.
    /// Does not touch <c>service_role</c> or the membership of <c>app_api</c> in <c>authenticated</c>. No model changes.
    /// </summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261207120000_RevokeClientRolePrivileges")]
    public partial class RevokeClientRolePrivileges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("revoke all on all tables in schema public from anon, authenticated;");
            migrationBuilder.Sql("revoke all on all sequences in schema public from anon, authenticated;");
            migrationBuilder.Sql("""
                do $$
                declare creator text;
                begin
                  for creator in select distinct d.defaclrole::regrole::text from pg_default_acl d where d.defaclnamespace = 'public'::regnamespace loop
                    begin
                      execute format('alter default privileges for role %s in schema public revoke all on tables from anon, authenticated', creator);
                      execute format('alter default privileges for role %s in schema public revoke all on sequences from anon, authenticated', creator);
                    exception when insufficient_privilege then
                      raise notice 'Could not revoke the default privileges of role % (the migrator is not a member): its new tables need their own revoke.', creator;
                    end;
                  end loop;
                end $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Not reversed: granting those privileges back would reopen the tables to Supabase's REST API (B1).
        }
    }
}
