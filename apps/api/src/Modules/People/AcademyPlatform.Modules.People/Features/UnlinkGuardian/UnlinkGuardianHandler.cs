using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.UnlinkGuardian;

public sealed class UnlinkGuardianHandler(AppDbContext db)
{
    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El acudiente no está vinculado a ese jugador.", StatusCodes.Status404NotFound);
    private static readonly Error IsPrimary = new("GUARDIAN_IS_PRIMARY", "Acudiente principal", "Primero elige otro acudiente principal.", StatusCodes.Status409Conflict);
    private static readonly Error HasConsents = new("GUARDIAN_HAS_CONSENTS", "Autorizaciones vigentes", "Primero revoca las autorizaciones que dio por este jugador.", StatusCodes.Status409Conflict);

    public Task<Result> Handle(Guid playerId, Guid guardianId, CancellationToken ct) =>
        SerializableTransaction.RunRetryingConflictsAsync(db, () => UnlinkAsync(playerId, guardianId, ct), ct);

    private async Task<Result> UnlinkAsync(Guid playerId, Guid guardianId, CancellationToken ct)
    {
        GuardianLink? link = await db.Set<GuardianLink>().SingleOrDefaultAsync(l => l.PlayerId == playerId && l.GuardianId == guardianId, ct);
        if (link is null)
        {
            return NotFound;
        }

        if (link.IsPrimary)
        {
            return IsPrimary;
        }

        if (await db.Set<DataConsent>().AnyAsync(c => c.SubjectPersonId == playerId && c.GrantedByPersonId == guardianId && c.RevokedAt == null, ct))
        {
            return HasConsents;
        }

        db.Remove(link);
        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
