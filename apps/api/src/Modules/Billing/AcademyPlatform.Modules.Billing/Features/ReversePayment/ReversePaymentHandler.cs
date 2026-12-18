using AcademyPlatform.Modules.Billing.Domain;
using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.People.Contracts;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.ReversePayment;

public sealed class ReversePaymentHandler(
    AppDbContext db, IPlayerDirectory people, IOwnProfile profile, ITenantContext tenant, TimeProvider time)
{
    public async Task<Result<PaymentResponse>> Handle(Guid paymentId, ReversePaymentRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        string reason = request.Reason!.Trim();
        string? reversedBy = await profile.FullNameAsync(ct);
        return await SerializableTransaction.RunRetryingConflictsAsync(
            db, () => ReverseAsync(paymentId, reason, reversedBy, ct), ct, SerializableTransaction.AttemptsForTenSimultaneousPayments);
    }

    private async Task<Result<PaymentResponse>> ReverseAsync(Guid paymentId, string reason, string? reversedBy, CancellationToken ct)
    {
        if (await db.Set<Payment>().SingleOrDefaultAsync(p => p.Id == paymentId, ct) is not { } payment)
        {
            return PaymentErrors.PaymentNotFound;
        }

        if (payment.Status == PaymentStatus.Reversed)
        {
            return PaymentErrors.PaymentAlreadyReversed;
        }

        payment.Reverse(tenant.MemberId!.Value, reversedBy, reason, time.GetUtcNow());
        await RestoreChargesAsync(paymentId, ct);
        await db.SaveChangesAsync(ct);
        return await PaymentResponse.FromSavedRowAsync(db, people, paymentId, ct);
    }

    private async Task RestoreChargesAsync(Guid paymentId, CancellationToken ct)
    {
        List<Charge> charges = await db.Set<Charge>()
            .Where(c => db.Set<PaymentAllocation>().Any(a => a.PaymentId == paymentId && a.ChargeId == c.Id))
            .ToListAsync(ct);
        Dictionary<Guid, decimal> paidByOthers = await ConfirmedAllocations.Of(db)
            .Where(a => a.PaymentId != paymentId)
            .PaidByChargeAsync([.. charges.Select(c => c.Id)], ct);
        foreach (Charge charge in charges)
        {
            charge.Status = ChargeBalance.StatusFor(charge.Amount, paidByOthers.GetValueOrDefault(charge.Id));
        }
    }
}
