using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.ReversePayment;

internal static class ReversePaymentEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPost("/payments/{paymentId:guid}/reverse", async (Guid paymentId, ReversePaymentRequest request, ReversePaymentHandler handler, CancellationToken ct) =>
                (await handler.Handle(paymentId, request, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithValidation<ReversePaymentRequest>()
            .WithName("ReversePayment")
            .WithTags("Billing")
            .Produces<PaymentResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
