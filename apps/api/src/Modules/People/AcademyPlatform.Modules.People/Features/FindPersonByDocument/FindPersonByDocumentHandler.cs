using AcademyPlatform.Modules.People.Domain;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.FindPersonByDocument;

public sealed class FindPersonByDocumentHandler(AppDbContext db, IAcademyClock clock)
{
    private static readonly Error InvalidDocument = new("VALIDATION_ERROR", "Datos inválidos", "documentType y documentNumber van juntos, con un tipo conocido.", StatusCodes.Status400BadRequest, "documentType");
    private static readonly Dictionary<string, DocumentType> TypeByCode = Enum.GetValues<DocumentType>().ToDictionary(t => UpperSnake.ToCode(t.ToString()), StringComparer.Ordinal);

    public async Task<Result<PersonByDocumentResponse>> Handle(string? documentType, string? documentNumber, CancellationToken ct)
    {
        if (documentType is null || !TypeByCode.TryGetValue(documentType, out DocumentType type)
            || string.IsNullOrWhiteSpace(documentNumber) || PersonSearch.IsInvalid(documentNumber))
        {
            return InvalidDocument;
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
                p.Phone,
                p.BirthDate,
                IsPlayer = db.Set<Player>().Any(x => x.PersonId == p.Id),
                IsGuardian = db.Set<Guardian>().Any(x => x.PersonId == p.Id),
            })
            .ToListAsync(ct);

        DateOnly today = await clock.TodayAsync(ct);
        var adults = sameNumber.Where(p => p.BirthDate is not { } birthDate || Age.IsAdult(birthDate, today)).ToList();

        Guid[] guardianIds = [.. adults.Where(p => p.IsGuardian).Select(p => p.Id)];
        var links = await db.Set<GuardianLink>().Where(l => guardianIds.Contains(l.GuardianId))
            .Join(db.Set<Person>(), l => l.PlayerId, p => p.Id, (l, p) => new { Link = l, Player = p })
            .OrderBy(x => x.Player.BirthDate).ThenBy(x => x.Player.FirstName).ThenBy(x => x.Player.Id)
            .Select(x => new { x.Link.GuardianId, x.Player.FirstName, x.Link.Relationship })
            .ToListAsync(ct);
        ILookup<Guid, FoundPersonPlayer> inCharge = links.ToLookup(l => l.GuardianId, l => new FoundPersonPlayer(l.FirstName, l.Relationship));

        FoundPerson[] found = [.. adults.Select(p => new FoundPerson(p.Id, p.FirstName, p.LastName, p.DocumentType, p.Phone, p.IsPlayer, p.IsGuardian, [.. inCharge[p.Id]]))];

        return new PersonByDocumentResponse(
            found.FirstOrDefault(p => p.DocumentType == type),
            [.. found.Where(p => p.DocumentType != type)]);
    }
}
