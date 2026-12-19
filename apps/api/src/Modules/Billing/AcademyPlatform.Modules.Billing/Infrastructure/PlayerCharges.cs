using AcademyPlatform.Modules.Billing.Contracts;
using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Infrastructure;

internal sealed class PlayerCharges(AppDbContext db, IAcademyClock clock) : IPlayerCharges
{
    public Task<bool> HasChargesAsync(Guid playerId, CancellationToken ct) =>
        db.Set<Charge>().AnyAsync(c => c.PlayerId == playerId && c.Status != ChargeStatus.Void, ct);

    public Task<bool> HasPaymentsAsync(Guid playerId, CancellationToken ct) =>
        db.Set<Payment>().AnyAsync(
            p => p.PayerGuardianId == playerId
                || db.Set<PaymentAllocation>().Any(a => a.PaymentId == p.Id && db.Set<Charge>().Any(c => c.Id == a.ChargeId && c.PlayerId == playerId)),
            ct);

    public async Task<IReadOnlyList<Guid>> PlayersWithChargesAsync(CancellationToken ct)
    {
        IQueryable<Guid> charged = db.Set<Charge>()
            .Where(c => c.PlayerId != null && c.Status != ChargeStatus.Void)
            .Select(c => c.PlayerId!.Value);
        IQueryable<Guid> recurring = db.Set<Enrollment>()
            .Where(e => e.Status != EnrollmentStatus.Ended && db.Set<EnrollmentItem>().Any(i => i.EnrollmentId == e.Id && i.VoidedAt == null))
            .Select(e => e.PlayerId);
        return await charged.Union(recurring).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Guid>> PlayersWithOverdueChargesAsync(DateOnly today, CancellationToken ct) =>
        await db.Set<ChargeWithBalance>().Overdue(today)
            .Where(c => c.PlayerId != null)
            .Select(c => c.PlayerId!.Value)
            .Distinct()
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Guid>> ResponsibleAmongAsync(IReadOnlyList<Guid> guardianIds, CancellationToken ct) =>
        await db.Set<Charge>()
            .Where(c => guardianIds.Contains(c.ResponsibleGuardianId) && c.Status != ChargeStatus.Void)
            .Select(c => c.ResponsibleGuardianId)
            .Distinct()
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Guid>> PayersAmongAsync(IReadOnlyList<Guid> guardianIds, CancellationToken ct) =>
        await db.Set<Payment>()
            .Where(p => guardianIds.Contains(p.PayerGuardianId))
            .Select(p => p.PayerGuardianId)
            .Distinct()
            .ToListAsync(ct);

    public async Task<PlayerBalance> BalanceAsync(Guid playerId, DateOnly today, CancellationToken ct) =>
        await db.Set<ChargeWithBalance>().Owed()
            .Where(c => c.PlayerId == playerId)
            .GroupBy(_ => 1)
            .Select(owed => new PlayerBalance(
                owed.Sum(c => c.Balance), owed.Count(), owed.Sum(c => c.DueDate < today ? c.Balance : 0), owed.Count(c => c.DueDate < today)))
            .SingleOrDefaultAsync(ct) ?? new PlayerBalance(0, 0, 0, 0);

    public async Task EndEnrollmentsAsync(Guid playerId, CancellationToken ct)
    {
        List<Enrollment> open = await db.Set<Enrollment>().Where(e => e.PlayerId == playerId && e.Status != EnrollmentStatus.Ended).ToListAsync(ct);
        if (open.Count == 0)
        {
            return;
        }

        DateOnly today = await clock.TodayAsync(ct);
        foreach (Enrollment enrollment in open)
        {
            enrollment.Status = EnrollmentStatus.Ended;
            enrollment.EndDate = today;
        }
    }
}
