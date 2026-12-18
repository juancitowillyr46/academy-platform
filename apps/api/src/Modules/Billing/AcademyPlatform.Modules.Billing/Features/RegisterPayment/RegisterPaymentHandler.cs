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
    // Payments at once all take the academy's next receipt number and retry in turn: 12 covers ten at once, 5 did not.
    private const int MaxAttempts = 12;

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
        // Serializable: of two payments on the same charge, key or receipt number, one reads again and sees the other's result.
        return await SerializableTransaction.RunAsync(db, () => RegisterAsync(idempotencyKey!, fingerprint, request, registeredBy, ct), ct, MaxAttempts);
    }

    private async Task<Result<PaymentResponse>> RegisterAsync(string key, string fingerprint, RegisterPaymentRequest request, string? registeredBy, CancellationToken ct)
    {
        if (await db.Set<Payment>().AsNoTracking().SingleOrDefaultAsync(p => p.IdempotencyKey == key, ct) is { } saved)
        {
            return saved.RequestHash == fingerprint ? await PaymentResponse.ForAsync(db, people, saved, ct) : PaymentErrors.IdempotencyKeyReused;
        }

        // The validator requires every value used here.
        Guid payer = request.PayerGuardianId!.Value;
        var amountByCharge = request.Allocations!.ToDictionary(a => a.ChargeId!.Value, a => a.Amount!.Value);
        if (await people.PlayersOfGuardianAsync(payer, ct) is not { } linkedPlayers)
        {
            return PaymentErrors.PayerNotFound;
        }

        List<Charge> charges = await db.Set<Charge>().Where(c => amountByCharge.Keys.Contains(c.Id)).ToListAsync(ct);
        if (charges.Count != amountByCharge.Count)
        {
            return PaymentErrors.ChargeNotFound;
        }

        if (charges.Any(c => c.PlayerId is not { } player || !linkedPlayers.Contains(player)))
        {
            return PaymentErrors.PayerNotLinked;
        }

        if (charges.Any(c => c.Status is ChargeStatus.Paid or ChargeStatus.Void))
        {
            return PaymentErrors.ChargeAlreadyPaid;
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
            RegisteredByMemberId = tenant.MemberId!.Value, // a tenant route always has the member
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
        return await StoredResponseAsync(payment.Id, ct);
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

    // Built from the saved row, so the first answer and a replay of the same key are the same body.
    private async Task<PaymentResponse> StoredResponseAsync(Guid paymentId, CancellationToken ct)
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
