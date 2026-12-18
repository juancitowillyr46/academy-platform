using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Tenancy.Features.RevokeInvitation;

public sealed class RevokeInvitationHandler(AppDbContext db)
{
    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El recurso solicitado no existe.", StatusCodes.Status404NotFound);
    private static readonly Error OwnerInvitation = new("INSUFFICIENT_ROLE", "Sin permiso", "La invitación del administrador(a) principal solo la cancela la plataforma.", StatusCodes.Status403Forbidden);
    private static readonly Error NotPending = new("INVITATION_NOT_PENDING", "Invitación no pendiente", "La invitación ya fue aceptada o cancelada.", StatusCodes.Status409Conflict);

    public Task<Result<RevokeInvitationResponse>> Handle(Guid invitationId, CancellationToken ct) =>
        SerializableTransaction.RunRetryingConflictsAsync(db, () => RevokeAsync(invitationId, ct), ct);

    private async Task<Result<RevokeInvitationResponse>> RevokeAsync(Guid invitationId, CancellationToken ct)
    {
        TenantInvitation? invitation = await db.Set<TenantInvitation>().SingleOrDefaultAsync(i => i.Id == invitationId, ct);
        if (invitation is null)
        {
            return NotFound;
        }

        if (invitation.Role == InvitationRole.Owner)
        {
            return OwnerInvitation;
        }

        if (invitation.AcceptedAt is not null || invitation.RevokedAt is not null)
        {
            return NotPending;
        }

        invitation.RevokedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
        return new RevokeInvitationResponse(invitation.Id, invitation.RevokedAt.Value);
    }
}
