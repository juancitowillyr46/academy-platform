using AcademyPlatform.Shared.Infrastructure.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.PreviewInvitation;

internal static class PreviewInvitationEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/api/v1/invitations/{token}", async (string token, PreviewInvitationHandler handler, CancellationToken ct) =>
                (await handler.Handle(token, ct)).ToOk())
            .AllowAnonymous()
            .WithName("PreviewInvitation")
            .WithTags("Invitations")
            .Produces<PreviewInvitationResponse>()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status410Gone);
}
