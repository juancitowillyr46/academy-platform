using AcademyPlatform.Modules.People.Domain;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.FindPersonByDocument;

public sealed class FindPersonByDocumentHandler(AppDbContext db, IAcademyClock clock)
{
    public async Task<Result<PersonByDocumentResponse>> Handle(string? documentType, string? documentNumber, CancellationToken ct)
    {
        if (documentType is null || !PersonQueries.TypeByCode.TryGetValue(documentType, out DocumentType type)
            || string.IsNullOrWhiteSpace(documentNumber) || PersonSearch.IsInvalid(documentNumber))
        {
            return PersonQueries.InvalidDocument;
        }

        // One row per document type at most: the age is decided in memory, as everywhere else (29 February included).
        string number = PersonQueries.NormalizeDocument(documentNumber.Trim());
        var sameNumber = await db.Set<Person>().AsNoTracking()
            .Where(p => p.DocumentNumber == number)
            .OrderBy(p => p.DocumentType)
            .Select(p => new
            {
                p.Id,
                p.FirstName,
                p.LastName,
                p.DocumentType,
                PhoneEnding = p.Phone == null ? null : p.Phone.Substring(p.Phone.Length >= 4 ? p.Phone.Length - 4 : 0),
                p.BirthDate,
                IsPlayer = db.Set<Player>().Any(x => x.PersonId == p.Id),
                IsGuardian = db.Set<Guardian>().Any(x => x.PersonId == p.Id),
            })
            .ToListAsync(ct);
        // The usual case while the document is being typed: nothing else to read.
        if (sameNumber.Count == 0)
        {
            return new PersonByDocumentResponse(null, []);
        }

        DateOnly today = await clock.TodayAsync(ct);
        var adults = sameNumber.Where(p => p.BirthDate is not { } birthDate || Age.IsAdult(birthDate, today)).ToList();

        Guid[] guardianIds = [.. adults.Where(p => p.IsGuardian).Select(p => p.Id)];
        List<PlayerInCharge> links = guardianIds.Length == 0
            ? []
            : await db.Set<GuardianLink>().PlayersInCharge(db.Set<Person>(), guardianIds).ToListAsync(ct);
        ILookup<Guid, FoundPersonPlayer> inCharge = links.ToLookup(l => l.GuardianId, l => new FoundPersonPlayer(l.FirstName, l.Relationship));

        FoundPerson[] found = [.. adults.Select(p => new FoundPerson(p.Id, p.FirstName, p.LastName, p.DocumentType, p.PhoneEnding, p.IsPlayer, p.IsGuardian, [.. inCharge[p.Id]]))];

        return new PersonByDocumentResponse(
            found.FirstOrDefault(p => p.DocumentType == type),
            [.. found.Where(p => p.DocumentType != type)]);
    }
}
