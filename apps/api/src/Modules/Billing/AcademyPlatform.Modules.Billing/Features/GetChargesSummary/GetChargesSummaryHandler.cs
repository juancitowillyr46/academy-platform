using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.GetChargesSummary;

public sealed class GetChargesSummaryHandler(AppDbContext db, IAcademyClock clock)
{
    public async Task<ChargesSummaryResponse> Handle(CancellationToken ct)
    {
        DateOnly today = await clock.TodayAsync(ct);
        return await db.Set<ChargeWithBalance>().Overdue(today)
            .GroupBy(_ => 1)
            .Select(all => new ChargesSummaryResponse(all.Sum(c => c.Balance), all.Select(c => c.ResponsibleGuardianId).Distinct().Count(), today))
            .SingleOrDefaultAsync(ct) ?? new ChargesSummaryResponse(0, 0, today);
    }
}
