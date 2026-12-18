using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.GetPayment;

internal static class GetPaymentEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/payments/{paymentId:guid}", async (Guid paymentId, GetPaymentHandler handler, CancellationToken ct) =>
                (await handler.Handle(paymentId, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithName("GetPayment")
            .WithTags("Billing")
            .Produces<PaymentResponse>()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
}
