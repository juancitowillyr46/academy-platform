using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.People.Contracts;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.GetReceipt;

public sealed class GetReceiptHandler(AppDbContext db, IPlayerDirectory people, IReceiptIssuers issuers, IAcademyClock clock, IPdfGenerator pdf)
{
    public async Task<Result<ReceiptFile>> Handle(Guid paymentId, CancellationToken ct)
    {
        if (await db.Set<Payment>().AsNoTracking().SingleOrDefaultAsync(p => p.Id == paymentId, ct) is not { } payment)
        {
            return PaymentErrors.PaymentNotFound;
        }

        Result<ReceiptIssuer> issuer = await issuers.CurrentAsync(ct);
        if (!issuer.IsSuccess)
        {
            return issuer.Error;
        }

        PaymentResponse saved = await PaymentResponse.ForAsync(db, people, payment, ct);
        string? payerDocument = await people.DocumentAsync(payment.PayerGuardianId, ct);
        PdfDocument receipt = ReceiptLayout.Of(saved, payerDocument, issuer.Value, await clock.TimeZoneAsync(ct));
        return new ReceiptFile($"receipt-{saved.ReceiptCode}.pdf", pdf.Render(receipt));
    }
}
