using System.Globalization;
using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.People.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features;

/// <summary>A payment as its receipt shows it (HU-05.01): what was saved when it was registered, never recalculated.</summary>
public sealed record PaymentResponse(
    Guid Id, string ReceiptCode, decimal Amount, PaymentMethod Method, string? Reference, DateOnly PaidOn, DateTimeOffset RegisteredAt,
    PaymentStatus Status, PaymentPayerResponse Payer, string? RegisteredByName, decimal PendingAfter, IReadOnlyList<PaymentAllocationResponse> Allocations)
{
    /// <summary>The only place that writes a receipt number: fixed prefix «RC» and 6 digits, more past 999.999.</summary>
    public static string ReceiptCodeOf(int number) => "RC-" + number.ToString("D6", CultureInfo.InvariantCulture);

    internal static async Task<PaymentResponse> ForAsync(AppDbContext db, IPlayerDirectory people, Payment payment, CancellationToken ct)
    {
        var allocations = await db.Set<PaymentAllocation>().AsNoTracking()
            .Where(a => a.PaymentId == payment.Id)
            .Join(db.Set<Charge>(), a => a.ChargeId, c => c.Id, (a, c) => new { a.ChargeId, c.DueDate, c.Description, c.PlayerId, a.Amount, a.BalanceAfter })
            .OrderBy(a => a.DueDate).ThenBy(a => a.Description).ThenBy(a => a.ChargeId) // oldest debt first, as the phone proposes it
            .ToListAsync(ct);
        Guid[] personIds = [payment.PayerGuardianId, .. allocations.Where(a => a.PlayerId is not null).Select(a => a.PlayerId!.Value).Distinct()];
        IReadOnlyDictionary<Guid, string> names = await people.FullNamesAsync(personIds, ct);
        return new PaymentResponse(
            payment.Id, ReceiptCodeOf(payment.ReceiptNumber), payment.Amount, payment.Method, payment.Reference, payment.PaidOn, payment.CreatedAt,
            payment.Status, new PaymentPayerResponse(payment.PayerGuardianId, names.GetValueOrDefault(payment.PayerGuardianId)), payment.RegisteredByName,
            payment.PendingAfter,
            [.. allocations.Select(a => new PaymentAllocationResponse(
                a.ChargeId, a.Description, a.PlayerId is { } player ? names.GetValueOrDefault(player) : null, a.Amount, a.BalanceAfter))]);
    }
}

public sealed record PaymentPayerResponse(Guid Id, string? FullName);

public sealed record PaymentAllocationResponse(Guid ChargeId, string Description, string? PlayerName, decimal Amount, decimal BalanceAfter);
