using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.GetPaymentsSummary;

public sealed class GetPaymentsSummaryHandler(AppDbContext db)
{
    private static readonly Error PaidOnRequired =
        new("VALIDATION_ERROR", "Datos inválidos", "Indica el día de los pagos.", StatusCodes.Status400BadRequest, "paidOn");

    public async Task<Result<PaymentsSummaryResponse>> Handle(DateOnly? paidOn, CancellationToken ct)
    {
        if (paidOn is null)
        {
            return PaidOnRequired;
        }

        return await db.Set<Payment>()
            .Where(p => p.PaidOn == paidOn && p.Status == PaymentStatus.Confirmed)
            .GroupBy(_ => 1)
            .Select(day => new PaymentsSummaryResponse(day.Sum(p => p.Amount), day.Count()))
            .SingleOrDefaultAsync(ct) ?? new PaymentsSummaryResponse(0, 0);
    }
}
