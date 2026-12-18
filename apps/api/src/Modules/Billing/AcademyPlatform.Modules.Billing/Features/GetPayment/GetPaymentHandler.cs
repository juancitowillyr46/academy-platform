using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.People.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.GetPayment;

public sealed class GetPaymentHandler(AppDbContext db, IPlayerDirectory people)
{
    public async Task<Result<PaymentResponse>> Handle(Guid paymentId, CancellationToken ct) =>
        await db.Set<Payment>().AsNoTracking().SingleOrDefaultAsync(p => p.Id == paymentId, ct) is { } payment
            ? await PaymentResponse.ForAsync(db, people, payment, ct)
            : PaymentErrors.PaymentNotFound;
}
