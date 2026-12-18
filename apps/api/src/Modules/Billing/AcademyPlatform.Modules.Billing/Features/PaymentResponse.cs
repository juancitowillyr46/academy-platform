using System.Globalization;
using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.People.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features;

/// <summary>A payment as its receipt shows it: what was saved when it was registered, never recalculated.</summary>
public sealed record PaymentResponse(
    Guid Id, string ReceiptCode, decimal Amount, PaymentMethod Method, string? Reference, DateOnly PaidOn, DateTimeOffset RegisteredAt,
    PaymentStatus Status, PaymentPayerResponse Payer, string? RegisteredByName, decimal PendingAfter, IReadOnlyList<PaymentAllocationResponse> Allocations, PaymentReversalResponse? Reversal)
{
    /// <summary>The only place that writes a receipt number: fixed prefix «RC» and 6 digits, more past 999.999.</summary>
    public static string ReceiptCodeOf(int number) => "RC-" + number.ToString("D6", CultureInfo.InvariantCulture);

    internal static async Task<PaymentResponse> FromSavedRowAsync(AppDbContext db, IPlayerDirectory people, Guid paymentId, CancellationToken ct)
    {
        Payment saved = await db.Set<Payment>().AsNoTracking().SingleAsync(p => p.Id == paymentId, ct);
        return await ForAsync(db, people, saved, ct);
    }

    internal static async Task<PaymentResponse> ForAsync(AppDbContext db, IPlayerDirectory people, Payment payment, CancellationToken ct)
    {
        var oldestDebtFirst = await db.Set<PaymentAllocation>().AsNoTracking()
            .Where(a => a.PaymentId == payment.Id)
            .Join(db.Set<Charge>(), a => a.ChargeId, c => c.Id, (a, c) => new { a.ChargeId, c.DueDate, c.Description, c.PlayerId, a.Amount, a.BalanceAfter })
            .OrderBy(a => a.DueDate).ThenBy(a => a.Description).ThenBy(a => a.ChargeId)
            .ToListAsync(ct);
        Guid[] personIds = [payment.PayerGuardianId, .. oldestDebtFirst.Select(a => a.PlayerId).OfType<Guid>().Distinct()];
        IReadOnlyDictionary<Guid, PersonName> names = await people.NamesAsync(personIds, ct);
        return new PaymentResponse(
            Id: payment.Id,
            ReceiptCode: ReceiptCodeOf(payment.ReceiptNumber),
            Amount: payment.Amount,
            Method: payment.Method,
            Reference: payment.Reference,
            PaidOn: payment.PaidOn,
            RegisteredAt: payment.CreatedAt,
            Status: payment.Status,
            Payer: new PaymentPayerResponse(payment.PayerGuardianId, names.GetValueOrDefault(payment.PayerGuardianId)?.FullName),
            RegisteredByName: payment.RegisteredByName,
            PendingAfter: payment.PendingAfter,
            Allocations: [.. oldestDebtFirst.Select(a => new PaymentAllocationResponse(
                ChargeId: a.ChargeId,
                Description: a.Description,
                PlayerName: a.PlayerId is { } player ? names.GetValueOrDefault(player)?.FullName : null,
                Amount: a.Amount,
                BalanceAfter: a.BalanceAfter))],
            Reversal: PaymentReversalResponse.Of(payment));
    }
}

public sealed record PaymentPayerResponse(Guid Id, string? FullName);

public sealed record PaymentAllocationResponse(Guid ChargeId, string Description, string? PlayerName, decimal Amount, decimal BalanceAfter);

/// <summary>Present only when the payment was reversed: its receipt is void.</summary>
public sealed record PaymentReversalResponse(DateTimeOffset ReversedAt, string? ReversedByName, string Reason)
{
    internal static PaymentReversalResponse? Of(Payment payment) =>
        payment is { ReversedAt: { } reversedAt, ReversalReason: { } reason }
            ? new PaymentReversalResponse(reversedAt, payment.ReversedByName, reason)
            : null;
}
