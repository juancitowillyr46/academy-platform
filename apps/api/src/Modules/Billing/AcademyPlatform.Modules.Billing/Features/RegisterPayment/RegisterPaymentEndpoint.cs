using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.RegisterPayment;

internal static class RegisterPaymentEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPost("/payments", async (Guid tenantId, [FromHeader(Name = IdempotencyKey.Header)] string? idempotencyKey,
                RegisterPaymentRequest request, RegisterPaymentHandler handler, CancellationToken ct) =>
                (await handler.Handle(idempotencyKey, request, ct)).ToCreated(p => $"/api/v1/tenants/{tenantId}/payments/{p.Id}"))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithValidation<RegisterPaymentRequest>()
            .WithName("RegisterPayment")
            .WithTags("Billing")
            .Produces<PaymentResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
