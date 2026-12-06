using System.Data;
using System.Data.Common;
using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AcademyPlatform.Modules.Tenancy.Features.RevokeInvitation;

public sealed class RevokeInvitationHandler(AppDbContext db)
{
    private const string SerializationFailure = "40001";
    private const int MaxAttempts = 5;

    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El recurso solicitado no existe.", StatusCodes.Status404NotFound);
    private static readonly Error OwnerInvitation = new("INSUFFICIENT_ROLE", "Sin permiso", "La invitación del administrador(a) principal solo la cancela la plataforma.", StatusCodes.Status403Forbidden);
    private static readonly Error NotPending = new("INVITATION_NOT_PENDING", "Invitación no pendiente", "La invitación ya fue aceptada o cancelada.", StatusCodes.Status409Conflict);

    public async Task<Result<RevokeInvitationResponse>> Handle(Guid invitationId, CancellationToken ct)
    {
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await RevokeAsync(invitationId, ct);
            }
            catch (Exception ex) when (attempt < MaxAttempts && ex.GetBaseException() is DbException { SqlState: SerializationFailure })
            {
                // accept_invitation (or another revoke) changed the row in between: read it again; it is no longer pending.
                db.ChangeTracker.Clear();
            }
        }
    }

    // Repeatable read rejects a stale write, as in SaveLegalProfile: revoking and accepting at once never leave the invitation both accepted and revoked.
    private async Task<Result<RevokeInvitationResponse>> RevokeAsync(Guid invitationId, CancellationToken ct)
    {
        await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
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
        await transaction.CommitAsync(ct);
        return new RevokeInvitationResponse(invitation.Id, invitation.RevokedAt.Value);
    }
}
