using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AcademyPlatform.Modules.Billing.Domain;
using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.People.Contracts;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.RegisterPayment;

public sealed class RegisterPaymentHandler(
    AppDbContext db, IPlayerDirectory people, IAcademyClock clock, IOwnProfile profile, ITenantContext tenant)
{
    private const int AttemptsForTenSimultaneousPayments = 12;

    public async Task<Result<PaymentResponse>> Handle(string? idempotencyKey, RegisterPaymentRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (IdempotencyKey.Check(idempotencyKey) is { } invalidKey)
        {
            return invalidKey;
        }

        if (request.PaidOn > await clock.TodayAsync(ct))
        {
            return PaymentErrors.FuturePaidOn;
        }

        string? registeredBy = await profile.FullNameAsync(ct);
        string fingerprint = RequestFingerprint(request);
        return await SerializableTransaction.RunRetryingConflictsAsync(db, () => RegisterAsync(idempotencyKey!, fingerprint, request, registeredBy, ct), ct, AttemptsForTenSimultaneousPayments);
    }

    private async Task<Result<PaymentResponse>> RegisterAsync(string key, string fingerprint, RegisterPaymentRequest request, string? registeredBy, CancellationToken ct)
    {
        if (await db.Set<Payment>().AsNoTracking().SingleOrDefaultAsync(p => p.IdempotencyKey == key, ct) is { } saved)
        {
            return saved.RequestHash == fingerprint ? await PaymentResponse.ForAsync(db, people, saved, ct) : PaymentErrors.IdempotencyKeyReused;
        }

        Guid payer = request.PayerGuardianId!.Value;
        var amountByCharge = request.Allocations!.ToDictionary(a => a.ChargeId!.Value, a => a.Amount!.Value);
        if (await people.PlayersOfGuardianAsync(payer, ct) is not { } linkedPlayers)
        {
            return PaymentErrors.PayerNotFound;
        }

        List<Charge> charges = await db.Set<Charge>().Where(c => amountByCharge.Keys.Contains(c.Id)).ToListAsync(ct);
        if (WhyChargesCannotBePaid(charges, amountByCharge.Count, linkedPlayers) is { } reason)
        {
            return reason;
        }

        Dictionary<Guid, decimal> paidBefore = await AllocationsOfConfirmedPayments()
            .Where(a => amountByCharge.Keys.Contains(a.ChargeId))
            .GroupBy(a => a.ChargeId)
            .ToDictionaryAsync(g => g.Key, g => g.Sum(a => a.Amount), ct);
        if (charges.Any(c => amountByCharge[c.Id] > c.Amount - paidBefore.GetValueOrDefault(c.Id)))
        {
            return PaymentErrors.AllocationExceedsBalance;
        }

        decimal amount = request.Amount!.Value;
        int receiptNumber = await NextReceiptNumberAsync(ct);
        decimal pendingAfter = await ResponsibleDebtBeforeAsync(charges, ct) - amount;
        var payment = new Payment
        {
            Id = Guid.CreateVersion7(),
            PayerGuardianId = payer,
            Amount = amount,
            Method = request.Method!.Value,
            Reference = Clean(request.Reference),
            PaidOn = request.PaidOn!.Value,
            Notes = Clean(request.Notes),
            ReceiptNumber = receiptNumber,
            RegisteredByMemberId = tenant.MemberId!.Value,
            RegisteredByName = registeredBy,
            PendingAfter = pendingAfter,
            IdempotencyKey = key,
            RequestHash = fingerprint,
        };
        db.Add(payment);
        foreach (Charge charge in charges)
        {
            Allocate(payment, charge, amountByCharge[charge.Id], paidBefore.GetValueOrDefault(charge.Id));
        }

        await db.SaveChangesAsync(ct);
        return await ResponseFromSavedRowAsync(payment.Id, ct);
    }

    private static Error? WhyChargesCannotBePaid(List<Charge> charges, int requestedCount, IReadOnlyCollection<Guid> playersOfPayer)
    {
        if (charges.Count != requestedCount)
        {
            return PaymentErrors.ChargeNotFound;
        }

        if (charges.Any(c => c.PlayerId is not { } player || !playersOfPayer.Contains(player)))
        {
            return PaymentErrors.PayerNotLinked;
        }

        return charges.Any(c => c.Status is ChargeStatus.Paid or ChargeStatus.Void) ? PaymentErrors.ChargeAlreadyPaid : null;
    }

    private void Allocate(Payment payment, Charge charge, decimal amount, decimal paidBefore)
    {
        decimal paidAfter = paidBefore + amount;
        charge.Status = ChargeBalance.StatusFor(charge.Amount, paidAfter);
        db.Add(new PaymentAllocation
        {
            Id = Guid.CreateVersion7(),
            PaymentId = payment.Id,
            ChargeId = charge.Id,
            Amount = amount,
            BalanceAfter = charge.Amount - paidAfter,
        });
    }

    private async Task<PaymentResponse> ResponseFromSavedRowAsync(Guid paymentId, CancellationToken ct)
    {
        Payment stored = await db.Set<Payment>().AsNoTracking().SingleAsync(p => p.Id == paymentId, ct);
        return await PaymentResponse.ForAsync(db, people, stored, ct);
    }

    private IQueryable<PaymentAllocation> AllocationsOfConfirmedPayments() =>
        db.Set<PaymentAllocation>().Where(a => db.Set<Payment>().Any(p => p.Id == a.PaymentId && p.Status == PaymentStatus.Confirmed));

    private async Task<decimal> ResponsibleDebtBeforeAsync(List<Charge> charges, CancellationToken ct)
    {
        List<Guid> responsible = [.. charges.Select(c => c.ResponsibleGuardianId).Distinct()];
        IQueryable<Charge> owed = db.Set<Charge>().Where(c => responsible.Contains(c.ResponsibleGuardianId) && c.Status != ChargeStatus.Void);
        decimal charged = await owed.SumAsync(c => c.Amount, ct);
        decimal paid = await AllocationsOfConfirmedPayments().Where(a => owed.Any(c => c.Id == a.ChargeId)).SumAsync(a => a.Amount, ct);
        return charged - paid;
    }

    private async Task<int> NextReceiptNumberAsync(CancellationToken ct)
    {
        if (await db.Set<ReceiptCounter>().SingleOrDefaultAsync(ct) is { } counter)
        {
            counter.LastNumber++;
            return counter.LastNumber;
        }

        db.Add(new ReceiptCounter { LastNumber = 1 });
        return 1;
    }

    private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private static string RequestFingerprint(RegisterPaymentRequest request)
    {
        string normalized = JsonSerializer.Serialize(new object?[]
        {
            request.PayerGuardianId, Money(request.Amount), request.Method?.ToString(), Clean(request.Reference),
            request.PaidOn?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), Clean(request.Notes),
            request.Allocations!.Select(a => new object?[] { a.ChargeId, Money(a.Amount) }),
        });
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)));
    }

    private static string? Money(decimal? value) => value?.ToString("0.00", CultureInfo.InvariantCulture);
}
