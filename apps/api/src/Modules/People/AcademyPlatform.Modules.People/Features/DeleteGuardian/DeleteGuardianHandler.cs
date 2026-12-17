using System.Data;
using System.Data.Common;
using AcademyPlatform.Modules.Billing.Contracts;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AcademyPlatform.Modules.People.Features.DeleteGuardian;

public sealed class DeleteGuardianHandler(AppDbContext db, IPlayerCharges charges)
{
    private const string SerializationFailure = "40001";
    private const int MaxAttempts = 5;

    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El acudiente no existe.", StatusCodes.Status404NotFound);
    private static readonly Error InUse = new("GUARDIAN_IN_USE", "Acudiente en uso", "Primero quita al acudiente de sus jugadores.", StatusCodes.Status409Conflict);
    private static readonly Error HasConsents = new("GUARDIAN_HAS_CONSENTS", "Autorizaciones vigentes", "Primero revoca las autorizaciones vigentes de este acudiente.", StatusCodes.Status409Conflict);
    private static readonly Error OtherRole = new("PERSON_HAS_OTHER_ROLE", "Tiene otro rol", "Esta persona también es jugador: bórrala como jugador.", StatusCodes.Status409Conflict);

    private static readonly Error HasCharges = new("GUARDIAN_IN_USE", "Acudiente en uso", "El acudiente responde por cobros sin anular.", StatusCodes.Status409Conflict);
    private static readonly Error HasPayments = new("GUARDIAN_IN_USE", "Acudiente en uso", "El acudiente tiene pagos registrados.", StatusCodes.Status409Conflict);

    public async Task<Result> Handle(Guid guardianId, CancellationToken ct)
    {
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await DeleteAsync(guardianId, ct);
            }
            catch (Exception ex) when (attempt < MaxAttempts && ex.GetBaseException() is DbException { SqlState: SerializationFailure })
            {
                // Another request linked this guardian or registered a consent in between: read again.
                db.ChangeTracker.Clear();
            }
        }
    }

    // Serializable: linking or consenting at the same time (both serializable) makes one of them retry.
    // Deletes the whole person, never a single role (see DeletePlayerHandler).
    private async Task<Result> DeleteAsync(Guid guardianId, CancellationToken ct)
    {
        await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        Guardian? guardian = await db.Set<Guardian>().SingleOrDefaultAsync(g => g.PersonId == guardianId, ct);
        if (guardian is null)
        {
            return NotFound;
        }

        if (await db.Set<GuardianLink>().AnyAsync(l => l.GuardianId == guardianId, ct))
        {
            return InUse;
        }

        if ((await charges.ResponsibleAmongAsync([guardianId], ct)).Count > 0)
        {
            return HasCharges;
        }

        if ((await charges.PayersAmongAsync([guardianId], ct)).Count > 0)
        {
            return HasPayments;
        }

        if (await db.Set<DataConsent>().AnyAsync(c => (c.SubjectPersonId == guardianId || c.GrantedByPersonId == guardianId) && c.RevokedAt == null, ct))
        {
            return HasConsents;
        }

        if (await db.Set<Player>().AnyAsync(p => p.PersonId == guardianId, ct))
        {
            return OtherRole;
        }

        db.Remove(guardian);
        db.Remove(await db.Set<Person>().SingleAsync(p => p.Id == guardianId, ct));
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return Result.Success();
    }
}
