using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.People.Contracts;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.GetAccountStatement;

public sealed class GetAccountStatementHandler(AppDbContext db, IPlayerDirectory people, IAcademyClock clock)
{
    private const int RecentPaymentCount = 5;

    public async Task<Result<AccountStatementResponse>> Handle(Guid guardianId, CancellationToken ct)
    {
        if (await PersonFilter.CheckAsync(people, playerId: null, guardianId, ct) is { } guardianNotFound)
        {
            return guardianNotFound;
        }

        DateOnly today = await clock.TodayAsync(ct);
        List<ChargeWithBalance> owed = await db.Set<ChargeWithBalance>().Owed()
            .Where(c => c.ResponsibleGuardianId == guardianId)
            .OrderBy(c => c.DueDate).ThenBy(c => c.Id)
            .ToListAsync(ct);
        IReadOnlyDictionary<Guid, PersonName> names = await people.NamesAsync([guardianId, .. owed.Select(c => c.PlayerId).OfType<Guid>().Distinct()], ct);
        IReadOnlyList<StatementPayment> recentPayments = await RecentPaymentsAsync(guardianId, ct);

        return new AccountStatementResponse(
            Guardian: new StatementGuardian(guardianId, names.GetValueOrDefault(guardianId)?.FullName),
            Totals: new StatementTotals(
                Pending: owed.Sum(c => c.Balance),
                Overdue: owed.Where(c => c.IsOverdue(today)).Sum(c => c.Balance)),
            Players: ByPlayer(owed, names, today),
            RecentPayments: recentPayments);
    }

    private static IReadOnlyList<StatementPlayer> ByPlayer(List<ChargeWithBalance> owed, IReadOnlyDictionary<Guid, PersonName> names, DateOnly today) =>
        [.. owed
            .GroupBy(c => c.PlayerId)
            .Select(charges => new StatementPlayer(
                PlayerId: charges.Key,
                FullName: charges.Key is { } playerId ? names.GetValueOrDefault(playerId)?.FullName : null,
                Charges: [.. charges.Select(c => ToStatementCharge(c, today))]))
            .OrderBy(player => player.FullName, StringComparer.Ordinal).ThenBy(player => player.PlayerId)];

    private static StatementCharge ToStatementCharge(ChargeWithBalance charge, DateOnly today) => new(
        Id: charge.Id,
        Description: charge.Description,
        Amount: charge.Amount,
        Paid: charge.Paid,
        Balance: charge.Balance,
        DueDate: charge.DueDate,
        IsOverdue: charge.IsOverdue(today));

    private async Task<IReadOnlyList<StatementPayment>> RecentPaymentsAsync(Guid payerId, CancellationToken ct)
    {
        var payments = await db.Set<Payment>()
            .Where(p => p.PayerGuardianId == payerId)
            .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
            .Take(RecentPaymentCount)
            .Select(p => new { p.Id, p.PaidOn, p.Method, p.Amount, p.Status })
            .ToListAsync(ct);

        Guid[] paymentIds = [.. payments.Select(p => p.Id)];
        var concepts = (await db.Set<PaymentAllocation>()
            .Where(a => paymentIds.Contains(a.PaymentId))
            .Join(db.Set<Charge>(), a => a.ChargeId, c => c.Id, (a, c) => new { a.PaymentId, c.Description, c.DueDate })
            .OrderBy(paid => paid.DueDate).ThenBy(paid => paid.Description)
            .ToListAsync(ct)).ToLookup(paid => paid.PaymentId, paid => paid.Description);

        return [.. payments.Select(p => new StatementPayment(
            Id: p.Id,
            PaidOn: p.PaidOn,
            Method: p.Method,
            Concepts: [.. concepts[p.Id]],
            Amount: p.Amount,
            Status: p.Status))];
    }
}
