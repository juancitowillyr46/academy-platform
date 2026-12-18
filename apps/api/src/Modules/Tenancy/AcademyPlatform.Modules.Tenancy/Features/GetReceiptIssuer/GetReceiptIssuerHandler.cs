using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Kernel.Results;

namespace AcademyPlatform.Modules.Tenancy.Features.GetReceiptIssuer;

public sealed class GetReceiptIssuerHandler(IReceiptIssuers issuers)
{
    public async Task<Result<ReceiptIssuerResponse>> Handle(CancellationToken ct)
    {
        Result<ReceiptIssuer> issuer = await issuers.CurrentAsync(ct);
        return issuer.IsSuccess
            ? new ReceiptIssuerResponse(issuer.Value.DisplayName, issuer.Value.LegalName, issuer.Value.TaxId, issuer.Value.Footer)
            : issuer.Error;
    }
}
