using AcademyPlatform.Modules.People.Contracts;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Infrastructure;

internal sealed class PlayerDirectory(AppDbContext db) : IPlayerDirectory
{
    public Task<DirectoryPlayer?> FindAsync(Guid playerId, CancellationToken ct) =>
        db.Set<Player>()
            .Where(p => p.PersonId == playerId)
            .Join(db.Set<GuardianLink>().Where(l => l.IsPrimary), p => p.PersonId, l => l.PlayerId,
                (p, l) => new DirectoryPlayer(p.Status == PlayerStatus.Active, l.GuardianId))
            .SingleOrDefaultAsync(ct);

    public async Task<IReadOnlyList<Guid>?> PlayersOfGuardianAsync(Guid guardianId, CancellationToken ct) =>
        await db.Set<Guardian>()
            .Where(g => g.PersonId == guardianId)
            .Select(g => db.Set<GuardianLink>().Where(l => l.GuardianId == g.PersonId).Select(l => l.PlayerId).ToList())
            .SingleOrDefaultAsync(ct);

    public async Task<IReadOnlyDictionary<Guid, PersonName>> NamesAsync(IReadOnlyCollection<Guid> personIds, CancellationToken ct) =>
        await db.Set<Person>().IgnoreQueryFilters(["SoftDelete"])
            .Where(p => personIds.Contains(p.Id))
            .Select(p => new { p.Id, p.FirstName, p.LastName })
            .ToDictionaryAsync(p => p.Id, p => new PersonName(p.FirstName, p.LastName), ct);

    public async Task<string?> DocumentAsync(Guid personId, CancellationToken ct)
    {
        var document = await db.Set<Person>().IgnoreQueryFilters(["SoftDelete"])
            .Where(p => p.Id == personId && p.DocumentType != null && p.DocumentNumber != null)
            .Select(p => new { p.DocumentType, p.DocumentNumber })
            .SingleOrDefaultAsync(ct);
        return document is null ? null : $"{UpperSnake.ToCode(document.DocumentType.ToString()!)} {document.DocumentNumber}";
    }
}
