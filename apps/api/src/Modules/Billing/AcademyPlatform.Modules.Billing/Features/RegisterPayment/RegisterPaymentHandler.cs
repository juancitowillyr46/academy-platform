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
    // Every payment of an academy takes the next receipt number: the ones that arrive at once retry in turn.
    private const int MaxAttempts = 12;

    // Serializable: two payments on the same charge, two with the same key or two taking a receipt number at once make one read
    // again; it then finds the new balance, the saved payment or the next number.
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
        string hash = HashOf(request);
        return await SerializableTransaction.RunAsync(db, () => RegisterAsync(idempotencyKey!, hash, request, registeredBy, ct), ct, MaxAttempts);
    }

    private async Task<Result<PaymentResponse>> RegisterAsync(string key, string hash, RegisterPaymentRequest request, string? registeredBy, CancellationToken ct)
    {
        if (await db.Set<Payment>().AsNoTracking().SingleOrDefaultAsync(p => p.IdempotencyKey == key, ct) is { } saved)
        {
            return saved.RequestHash == hash ? await PaymentResponse.ForAsync(db, people, saved, ct) : PaymentErrors.IdempotencyKeyReused;
        }

        // The validator requires every value used here.
        Guid payer = request.PayerGuardianId!.Value;
        var allocations = request.Allocations!.ToDictionary(a => a.ChargeId!.Value, a => a.Amount!.Value);
        if (await people.PlayersOfGuardianAsync(payer, ct) is not { } linked)
        {
            return PaymentErrors.PayerNotFound;
        }

        List<Charge> charges = await db.Set<Charge>().Where(c => allocations.Keys.Contains(c.Id)).ToListAsync(ct);
        if (charges.Count != allocations.Count)
        {
            return PaymentErrors.ChargeNotFound;
        }

        if (charges.Any(c => c.PlayerId is not { } player || !linked.Contains(player)))
        {
            return PaymentErrors.PayerNotLinked;
        }

        if (charges.Any(c => c.Status is ChargeStatus.Paid or ChargeStatus.Void))
        {
            return PaymentErrors.ChargeAlreadyPaid;
        }

        Dictionary<Guid, decimal> paid = await ConfirmedAllocations()
            .Where(a => allocations.Keys.Contains(a.ChargeId))
            .GroupBy(a => a.ChargeId)
            .ToDictionaryAsync(g => g.Key, g => g.Sum(a => a.Amount), ct);
        if (charges.Any(c => allocations[c.Id] > c.Amount - paid.GetValueOrDefault(c.Id)))
        {
            return PaymentErrors.AllocationExceedsBalance;
        }

        var payment = new Payment
        {
            Id = Guid.CreateVersion7(),
            PayerGuardianId = payer,
            Amount = request.Amount!.Value,
            Method = request.Method!.Value,
            Reference = Clean(request.Reference),
            PaidOn = request.PaidOn!.Value,
            Notes = Clean(request.Notes),
            ReceiptNumber = await NextReceiptNumberAsync(ct),
            RegisteredByMemberId = tenant.MemberId!.Value, // a tenant route always has the member
            RegisteredByName = registeredBy,
            PendingAfter = await PendingAsync(charges, ct) - request.Amount.Value,
            IdempotencyKey = key,
            RequestHash = hash,
        };
        db.Add(payment);
        foreach (AllocationRequest allocation in request.Allocations!)
        {
            Charge charge = charges.Single(c => c.Id == allocation.ChargeId);
            decimal paidAfter = paid.GetValueOrDefault(charge.Id) + allocation.Amount!.Value;
            charge.Status = ChargeBalance.StatusFor(charge.Amount, paidAfter);
            db.Add(new PaymentAllocation
            {
                Id = Guid.CreateVersion7(),
                PaymentId = payment.Id,
                ChargeId = charge.Id,
                Amount = allocation.Amount.Value,
                BalanceAfter = charge.Amount - paidAfter,
            });
        }

        await db.SaveChangesAsync(ct);
        // Read back: the replay of the same key answers the same body, with the values as the database keeps them.
        Payment stored = await db.Set<Payment>().AsNoTracking().SingleAsync(p => p.Id == payment.Id, ct);
        return await PaymentResponse.ForAsync(db, people, stored, ct);
    }

    private IQueryable<PaymentAllocation> ConfirmedAllocations() =>
        db.Set<PaymentAllocation>().Where(a => db.Set<Payment>().Any(p => p.Id == a.PaymentId && p.Status == PaymentStatus.Confirmed));

    // The debt belongs to the responsible guardian of each charge: what all of them owe before this payment.
    private async Task<decimal> PendingAsync(List<Charge> charges, CancellationToken ct)
    {
        List<Guid> responsible = [.. charges.Select(c => c.ResponsibleGuardianId).Distinct()];
        IQueryable<Charge> owed = db.Set<Charge>().Where(c => responsible.Contains(c.ResponsibleGuardianId) && c.Status != ChargeStatus.Void);
        decimal charged = await owed.SumAsync(c => c.Amount, ct);
        decimal paid = await ConfirmedAllocations().Where(a => owed.Any(c => c.Id == a.ChargeId)).SumAsync(a => a.Amount, ct);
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

    // The same key must come with the same request: payer, amount, method, reference, date, notes and allocations.
    private static string HashOf(RegisterPaymentRequest request)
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
