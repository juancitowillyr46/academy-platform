using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyPlatform.Api.Migrations
{
    /// <summary>
    /// HU-04.11: the active players without enrollment get one without charges. Data only, no model changes; no author and no audit row.
    /// The ids are v4 (<c>gen_random_uuid()</c>), an exception to v7.
    /// </summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261231120000_EnrollExistingPlayers")]
    public partial class EnrollExistingPlayers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.Sql("""
                insert into public.enrollments (id, tenant_id, player_id, billing_day, start_date, status)
                select gen_random_uuid(), p.tenant_id, p.person_id, 5, p.joined_at, 'ACTIVE'
                from public.players p
                where p.status = 'ACTIVE' and p.deleted_at is null
                  and not exists (
                      select 1 from public.enrollments e
                      where e.tenant_id = p.tenant_id and e.player_id = p.person_id and e.status <> 'ENDED');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Enrollments are never deleted: there is nothing to undo.
        }
    }
}
