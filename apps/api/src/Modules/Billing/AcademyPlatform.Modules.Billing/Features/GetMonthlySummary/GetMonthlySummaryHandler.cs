using System.Globalization;
using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.GetMonthlySummary;

public sealed class GetMonthlySummaryHandler(AppDbContext db, IAcademyClock clock)
{
    private const int MonthCount = 6;

    public async Task<MonthlySummaryResponse> Handle(CancellationToken ct)
    {
        DateOnly today = await clock.TodayAsync(ct);
        var month = new DateOnly(today.Year, today.Month, 1);
        DateOnly nextMonth = month.AddMonths(1);

        List<MonthReceived> months = await ReceivedByMonthAsync(month.AddMonths(1 - MonthCount), nextMonth, ct);
        var charges = await db.Set<ChargeWithBalance>()
            .Where(c => c.DueDate >= month && c.DueDate < nextMonth && c.Status != ChargeStatus.Void)
            .GroupBy(_ => 1)
            .Select(all => new { Due = all.Sum(c => c.Amount), Paid = all.Sum(c => c.Paid) })
            .SingleOrDefaultAsync(ct);
        decimal overdueBefore = await db.Set<ChargeWithBalance>().Overdue(month).SumAsync(c => c.Balance, ct);

        return new MonthlySummaryResponse(months[^1].Month, months[^1].Received, charges?.Due ?? 0, charges?.Paid ?? 0, overdueBefore, months);
    }

    private async Task<List<MonthReceived>> ReceivedByMonthAsync(DateOnly from, DateOnly until, CancellationToken ct)
    {
        var received = await db.Set<Payment>()
            .Where(p => p.PaidOn >= from && p.PaidOn < until && p.Status == PaymentStatus.Confirmed)
            .GroupBy(p => new { p.PaidOn.Year, p.PaidOn.Month })
            .Select(m => new { m.Key.Year, m.Key.Month, Total = m.Sum(p => p.Amount) })
            .ToDictionaryAsync(m => new DateOnly(m.Year, m.Month, 1), m => m.Total, ct);
        return [.. Enumerable.Range(0, MonthCount)
            .Select(from.AddMonths)
            .Select(m => new MonthReceived(m.ToString("yyyy-MM", CultureInfo.InvariantCulture), received.GetValueOrDefault(m)))];
    }
}
