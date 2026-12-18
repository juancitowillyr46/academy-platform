using System.Data;
using System.Data.Common;
using AcademyPlatform.Modules.Billing.Contracts;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AcademyPlatform.Modules.People.Features.DeletePlayer;

public sealed class DeletePlayerHandler(AppDbContext db, IPlayerCharges charges)
{
    private const string SerializationFailure = "40001";
    private const int MaxAttempts = 5;

    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El jugador no existe.", StatusCodes.Status404NotFound);
    private static readonly Error HasConsents = new("PLAYER_HAS_CONSENTS", "Autorizaciones vigentes", "Primero revoca las autorizaciones sobre este jugador.", StatusCodes.Status409Conflict);
    private static readonly Error OtherRole = new("PERSON_HAS_OTHER_ROLE", "Tiene otro rol", "Primero quita a esta persona como acudiente de los otros jugadores.", StatusCodes.Status409Conflict);

    private static readonly Error InUse = new("PLAYER_IN_USE", "Jugador con cobros", "Primero quita sus cobros.", StatusCodes.Status409Conflict);

    public async Task<Result> Handle(Guid playerId, CancellationToken ct)
    {
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await DeleteWholePersonAsync(playerId, ct);
            }
            catch (Exception ex) when (attempt < MaxAttempts && ex.GetBaseException() is DbException { SqlState: SerializationFailure })
            {
                db.ChangeTracker.Clear();
            }
        }
    }

    private async Task<Result> DeleteWholePersonAsync(Guid playerId, CancellationToken ct)
    {
        await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        Player? player = await db.Set<Player>().SingleOrDefaultAsync(p => p.PersonId == playerId, ct);
        if (player is null)
        {
            return NotFound;
        }

        if (await db.Set<DataConsent>().AnyAsync(c => c.SubjectPersonId == playerId && c.RevokedAt == null, ct))
        {
            return HasConsents;
        }

        if (await db.Set<GuardianLink>().AnyAsync(l => l.GuardianId == playerId && l.PlayerId != playerId, ct))
        {
            return OtherRole;
        }

        if (await charges.HasChargesAsync(playerId, ct) || await AnswersForChargesOfOtherPlayersAsync(playerId, ct))
        {
            return InUse;
        }

        await charges.EndEnrollmentsAsync(playerId, ct);
        List<GuardianLink> links = await db.Set<GuardianLink>().Where(l => l.PlayerId == playerId).ToListAsync(ct);
        db.RemoveRange(links);
        db.Remove(player);
        await RemovePersonAndGuardianRoleAsync(playerId, ct);

        List<Guid> others = [.. links.Select(l => l.GuardianId).Where(id => id != playerId)];
        List<Guid> withoutPlayers = await GuardiansWithoutOtherPlayersRolesOrConsentsAsync(others, playerId, ct);
        foreach (Guid guardianId in await WithoutChargesOrPaymentsAsync(withoutPlayers, ct))
        {
            await RemovePersonAndGuardianRoleAsync(guardianId, ct);
        }

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return Result.Success();
    }

    private async Task<bool> AnswersForChargesOfOtherPlayersAsync(Guid personId, CancellationToken ct) =>
        (await charges.ResponsibleAmongAsync([personId], ct)).Count > 0;

    private Task<List<Guid>> GuardiansWithoutOtherPlayersRolesOrConsentsAsync(List<Guid> guardians, Guid deletedPlayerId, CancellationToken ct) =>
        db.Set<Guardian>()
            .Where(g => guardians.Contains(g.PersonId)
                && !db.Set<GuardianLink>().Any(l => l.GuardianId == g.PersonId && l.PlayerId != deletedPlayerId)
                && !db.Set<Player>().Any(p => p.PersonId == g.PersonId)
                && !db.Set<DataConsent>().Any(c => (c.SubjectPersonId == g.PersonId || c.GrantedByPersonId == g.PersonId) && c.RevokedAt == null))
            .Select(g => g.PersonId)
            .ToListAsync(ct);

    private async Task<IEnumerable<Guid>> WithoutChargesOrPaymentsAsync(List<Guid> guardians, CancellationToken ct)
    {
        IReadOnlyList<Guid> responsible = await charges.ResponsibleAmongAsync(guardians, ct);
        IReadOnlyList<Guid> payers = await charges.PayersAmongAsync(guardians, ct);
        return guardians.Except(responsible).Except(payers);
    }

    private async Task RemovePersonAndGuardianRoleAsync(Guid personId, CancellationToken ct)
    {
        if (await db.Set<Guardian>().SingleOrDefaultAsync(g => g.PersonId == personId, ct) is { } guardian)
        {
            db.Remove(guardian);
        }

        db.Remove(await db.Set<Person>().SingleAsync(p => p.Id == personId, ct));
    }
}
