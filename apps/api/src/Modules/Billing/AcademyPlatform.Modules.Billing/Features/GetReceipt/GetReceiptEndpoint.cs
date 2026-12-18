using System.Net.Mime;
using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.GetReceipt;

internal static class GetReceiptEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/payments/{paymentId:guid}/receipt", async (Guid paymentId, GetReceiptHandler handler, CancellationToken ct) =>
                ToPdf(await handler.Handle(paymentId, ct)))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithName("GetReceipt")
            .WithTags("Billing")
            .Produces<Stream>(StatusCodes.Status200OK, MediaTypeNames.Application.Pdf)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

    private static IResult ToPdf(Result<ReceiptFile> receipt) =>
        receipt.IsSuccess ? Results.File(receipt.Value.Content, MediaTypeNames.Application.Pdf, receipt.Value.Name) : receipt.Error.ToProblem();
}
