using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Paging;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.SearchGuardians;

public sealed class SearchGuardiansHandler(AppDbContext db, ITenantContext tenant)
{
    private const int DefaultPageSize = 20;

    private static readonly Error InvalidSearch = new("VALIDATION_ERROR", "Datos inválidos", "search admite hasta 100 caracteres, sin caracteres de control.", StatusCodes.Status400BadRequest, "search");
    private static readonly Error DocumentsHidden = new("INSUFFICIENT_ROLE", "Permiso insuficiente", "No tienes permiso para esta acción.", StatusCodes.Status403Forbidden);

    public async Task<Result<PagedResult<GuardianListItem>>> Handle(string? search, string? documentType, string? documentNumber, int? page, int? pageSize, CancellationToken ct)
    {
        if (PersonSearch.IsInvalid(search) || PersonSearch.IsInvalid(documentNumber))
        {
            return InvalidSearch;
        }

        bool byDocument = documentType is not null || documentNumber is not null;
        if (byDocument && (string.IsNullOrWhiteSpace(documentNumber) || documentType is null || !PersonQueries.TypeByCode.ContainsKey(documentType)))
        {
            return PersonQueries.InvalidDocument;
        }

        // The exact document tells whether someone exists: only for the roles that register people (HU-02.14).
        bool showPrivate = PrivateData.IsVisible(tenant);
        if (byDocument && !showPrivate)
        {
            return DocumentsHidden;
        }

        IQueryable<Person> matches = byDocument
            ? db.Set<Person>().WithDocument(PersonQueries.TypeByCode[documentType!], documentNumber!.Trim())
            : db.Set<Person>().Matching(search, showPrivate);
        var guardians = db.Set<Guardian>().Join(matches, g => g.PersonId, n => n.Id, (g, n) => n);

        int size = Math.Clamp(pageSize ?? DefaultPageSize, 1, PagedResult<GuardianListItem>.MaxPageSize);
        int number = Math.Clamp(page ?? 1, 1, int.MaxValue / size); // the offset must fit in an int
        int total = await guardians.CountAsync(ct);
        var rows = await guardians
            .OrderBy(n => SearchText.Normalize(n.LastName)).ThenBy(n => SearchText.Normalize(n.FirstName)).ThenBy(n => n.Id)
            .Skip((number - 1) * size).Take(size)
            .Select(n => new
            {
                n.Id,
                n.FirstName,
                n.LastName,
                DocumentType = showPrivate ? n.DocumentType : null,
                DocumentNumber = showPrivate ? n.DocumentNumber : null,
                Phone = showPrivate ? n.Phone : null,
            })
            .ToListAsync(ct);

        // One query for the players of the whole page.
        Guid[] ids = [.. rows.Select(r => r.Id)];
        List<PlayerInCharge> links = await db.Set<GuardianLink>().PlayersInCharge(db.Set<Person>(), ids).ToListAsync(ct);
        ILookup<Guid, GuardianListPlayer> players = links.ToLookup(l => l.GuardianId, l => new GuardianListPlayer(l.FirstName, l.Relationship));

        List<GuardianListItem> items = [.. rows.Select(r => new GuardianListItem(
            r.Id, r.FirstName + " " + r.LastName, r.FirstName, r.LastName, r.DocumentType, r.DocumentNumber, r.Phone,
            players[r.Id].Count(), [.. players[r.Id]]))];
        return PagedResult<GuardianListItem>.Create(items, number, size, total);
    }
}
