using AcademyPlatform.Modules.Billing.Contracts;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.DeleteGuardian;

public sealed class DeleteGuardianHandler(AppDbContext db, IPlayerCharges charges)
{
    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El acudiente no existe.", StatusCodes.Status404NotFound);
    private static readonly Error InUse = new("GUARDIAN_IN_USE", "Acudiente en uso", "Primero quita al acudiente de sus jugadores.", StatusCodes.Status409Conflict);
    private static readonly Error HasConsents = new("GUARDIAN_HAS_CONSENTS", "Autorizaciones vigentes", "Primero revoca las autorizaciones vigentes de este acudiente.", StatusCodes.Status409Conflict);
    private static readonly Error OtherRole = new("PERSON_HAS_OTHER_ROLE", "Tiene otro rol", "Esta persona también es jugador: bórrala como jugador.", StatusCodes.Status409Conflict);

    private static readonly Error HasCharges = new("GUARDIAN_IN_USE", "Acudiente en uso", "El acudiente responde por cobros sin anular.", StatusCodes.Status409Conflict);
    private static readonly Error HasPayments = new("GUARDIAN_IN_USE", "Acudiente en uso", "El acudiente tiene pagos registrados.", StatusCodes.Status409Conflict);

    public Task<Result> Handle(Guid guardianId, CancellationToken ct) =>
        SerializableTransaction.RunRetryingConflictsAsync(db, () => DeleteWholePersonAsync(guardianId, ct), ct);

    private async Task<Result> DeleteWholePersonAsync(Guid guardianId, CancellationToken ct)
    {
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

        if (await charges.PayersAmongAsync([guardianId], ct) is not [])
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
        return Result.Success();
    }
}
