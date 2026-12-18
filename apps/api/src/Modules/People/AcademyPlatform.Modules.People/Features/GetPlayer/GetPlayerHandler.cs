using AcademyPlatform.Modules.Billing.Contracts;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.GetPlayer;

public sealed class GetPlayerHandler(AppDbContext db, ITenantContext tenant, IAcademyClock clock, IPlayerCharges charges)
{
    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El jugador no existe.", StatusCodes.Status404NotFound);

    public async Task<Result<GetPlayerResponse>> Handle(Guid playerId, CancellationToken ct)
    {
        bool showPrivate = PrivateData.IsVisible(tenant);
        var player = await db.Set<Player>().Where(p => p.PersonId == playerId)
            .Join(db.Set<Person>(), p => p.PersonId, n => n.Id, (p, n) => new
            {
                n.FirstName,
                n.LastName,
                n.BirthDate,
                DocumentType = showPrivate ? n.DocumentType : null,
                DocumentNumber = showPrivate ? n.DocumentNumber : null,
                Phone = showPrivate ? n.Phone : null,
                Email = showPrivate ? n.Email : null,
                Gender = showPrivate ? n.Gender : null,
                p.Status,
                p.JoinedAt,
                LeagueCardNumber = showPrivate ? p.LeagueCardNumber : null,
                p.DominantFoot,
            })
            .SingleOrDefaultAsync(ct);
        if (player is null)
        {
            return NotFound;
        }

        List<PlayerGuardian> guardians = await db.Set<GuardianLink>().Where(l => l.PlayerId == playerId)
            .Join(db.Set<Person>(), l => l.GuardianId, g => g.Id, (l, g) => new { Link = l, Person = g })
            .OrderByDescending(x => x.Link.IsPrimary)
            .ThenBy(x => SearchText.Normalize(x.Person.LastName)).ThenBy(x => SearchText.Normalize(x.Person.FirstName)).ThenBy(x => x.Person.Id)
            .Select(x => new PlayerGuardian(
                x.Person.Id, x.Person.FirstName + " " + x.Person.LastName, showPrivate ? x.Person.Phone : null, x.Link.Relationship, x.Link.IsPrimary, x.Link.ReceivesNotifications))
            .ToListAsync(ct);

        List<PlayerPosition> positions = await db.Set<PlayerPosition>().Where(p => p.PlayerId == playerId).ToListAsync(ct);
        Position? primary = positions.Where(p => p.IsPrimary).Select(p => (Position?)p.Position).SingleOrDefault();
        List<Position> others = [.. positions.Where(p => !p.IsPrimary).Select(p => p.Position).Order()];

        // An unrevoked GENERAL consent, as in the search (HU-02.21); VIEWER cannot read consents (RLS), so the table is not queried.
        bool? hasActiveConsent = showPrivate
            ? await db.Set<DataConsent>().AnyAsync(c => c.SubjectPersonId == playerId && c.Purpose == ConsentPurpose.General && c.RevokedAt == null, ct)
            : null;

        DateOnly today = await clock.TodayAsync(ct);
        PlayerBalance? balance = showPrivate ? await charges.BalanceAsync(playerId, today, ct) : null;
        return new GetPlayerResponse(
            playerId, $"{player.FirstName} {player.LastName}", player.FirstName, player.LastName, player.BirthDate, PlayerAge.On(player.BirthDate, today), player.DocumentType, player.DocumentNumber, player.Phone, player.Email, player.Gender, player.Status, player.JoinedAt, player.LeagueCardNumber, player.DominantFoot, primary, others, hasActiveConsent, guardians, balance);
    }
}
