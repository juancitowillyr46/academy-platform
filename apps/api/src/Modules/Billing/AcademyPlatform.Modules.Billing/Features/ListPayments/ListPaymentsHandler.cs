using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.People.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Paging;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.ListPayments;

public sealed class ListPaymentsHandler(AppDbContext db, IPlayerDirectory people)
{
    public async Task<Result<PagedResult<PaymentListItem>>> Handle(
        DateOnly? paidOn, Guid? playerId, Guid? guardianId, int? page, int? pageSize, CancellationToken ct)
    {
        if (await PersonFilter.CheckAsync(people, playerId, guardianId, ct) is { } invalidPerson)
        {
            return invalidPerson;
        }

        var applied = db.Set<PaymentAllocation>()
            .Join(db.Set<Charge>(), a => a.ChargeId, c => c.Id, (a, c) => new { a.PaymentId, a.Amount, c.PlayerId, c.Description, c.DueDate })
            .Where(a => playerId == null || a.PlayerId == playerId);
        IQueryable<Payment> payments = db.Set<Payment>()
            .Where(p => (paidOn == null || p.PaidOn == paidOn) && (guardianId == null || p.PayerGuardianId == guardianId))
            .Where(p => playerId == null || applied.Any(a => a.PaymentId == p.Id));

        var window = PageWindow.From(page, pageSize);
        int total = await payments.CountAsync(ct);
        var rows = await payments
            .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
            .Skip(window.Skip).Take(window.Size)
            .Select(p => new { p.Id, p.ReceiptNumber, p.PayerGuardianId, p.Method, p.PaidOn, p.CreatedAt, p.Status })
            .ToListAsync(ct);

        Guid[] ids = [.. rows.Select(p => p.Id)];
        var appliedByPayment = (await applied
            .Where(a => ids.Contains(a.PaymentId))
            .OrderBy(a => a.DueDate).ThenBy(a => a.Description)
            .ToListAsync(ct)).ToLookup(a => a.PaymentId);
        IReadOnlyDictionary<Guid, PersonName> names = await people.NamesAsync([.. rows.Select(p => p.PayerGuardianId).Distinct()], ct);

        return window.ToResult([.. rows.Select(p => new PaymentListItem(
            Id: p.Id,
            ReceiptCode: PaymentResponse.ReceiptCodeOf(p.ReceiptNumber),
            PayerName: names.GetValueOrDefault(p.PayerGuardianId)?.FullName,
            Amount: appliedByPayment[p.Id].Sum(a => a.Amount), // a payment is always allocated in full
            Method: p.Method,
            PaidOn: p.PaidOn,
            RegisteredAt: p.CreatedAt,
            Status: p.Status,
            Concepts: [.. appliedByPayment[p.Id].Select(a => a.Description)]))], total);
    }
}
