using AcademyPlatform.Modules.Billing.Contracts;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.GetPlayersSummary;

public sealed class GetPlayersSummaryHandler(AppDbContext db, ITenantContext tenant, IAcademyClock clock, IPlayerCharges charges)
{
    public async Task<PlayersSummaryResponse> Handle(CancellationToken ct)
    {
        DateOnly today = await clock.TodayAsync(ct);
        var month = new DateOnly(today.Year, today.Month, 1);
        DateOnly nextMonth = month.AddMonths(1);
        IQueryable<Player> players = db.Set<Player>().Where(p => p.Status == PlayerStatus.Active);

        PlayersSummaryResponse summary = await players
            .GroupBy(_ => 1)
            .Select(all => new PlayersSummaryResponse(all.Count(), all.Count(p => p.JoinedAt >= month && p.JoinedAt < nextMonth), null, null))
            .SingleOrDefaultAsync(ct) ?? new PlayersSummaryResponse(0, 0, null, null);

        // RLS hides the charges from VIEWER: counting them would say that everyone is up to date.
        if (!PrivateData.IsVisible(tenant))
        {
            return summary;
        }

        IReadOnlyList<Guid> owing = await charges.PlayersWithOverdueChargesAsync(today, ct);
        int overdue = await players.CountAsync(p => owing.Contains(p.PersonId), ct);
        return summary with { UpToDate = summary.Active - overdue, Overdue = overdue };
    }
}
