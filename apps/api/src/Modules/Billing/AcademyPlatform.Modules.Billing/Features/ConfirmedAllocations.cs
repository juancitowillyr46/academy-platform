using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features;

internal static class ConfirmedAllocations
{
    public static IQueryable<PaymentAllocation> Of(AppDbContext db) =>
        db.Set<PaymentAllocation>().Where(a => db.Set<Payment>().Any(p => p.Id == a.PaymentId && p.Status == PaymentStatus.Confirmed));

    public static Task<Dictionary<Guid, decimal>> PaidByChargeAsync(this IQueryable<PaymentAllocation> allocations, IReadOnlyCollection<Guid> chargeIds, CancellationToken ct) =>
        allocations.Where(a => chargeIds.Contains(a.ChargeId))
            .GroupBy(a => a.ChargeId)
            .ToDictionaryAsync(g => g.Key, g => g.Sum(a => a.Amount), ct);
}
