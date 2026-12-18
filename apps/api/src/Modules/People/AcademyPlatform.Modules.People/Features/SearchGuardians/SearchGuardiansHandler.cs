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

        bool canSeePrivateData = PrivateData.IsVisible(tenant);
        if (byDocument && !canSeePrivateData)
        {
            return DocumentsHidden;
        }

        IQueryable<Person> matches = byDocument
            ? db.Set<Person>().WithDocument(PersonQueries.TypeByCode[documentType!], documentNumber!.Trim())
            : db.Set<Person>().Matching(search, canSeePrivateData);
        var guardians = db.Set<Guardian>().Join(matches, g => g.PersonId, n => n.Id, (g, n) => n);

        var window = PageWindow.From(page, pageSize);
        int total = await guardians.CountAsync(ct);
        var rows = await guardians
            .OrderBy(n => SearchText.Normalize(n.LastName)).ThenBy(n => SearchText.Normalize(n.FirstName)).ThenBy(n => n.Id)
            .Skip(window.Skip).Take(window.Size)
            .Select(n => new
            {
                n.Id,
                n.FirstName,
                n.LastName,
                DocumentType = canSeePrivateData ? n.DocumentType : null,
                DocumentNumber = canSeePrivateData ? n.DocumentNumber : null,
                Phone = canSeePrivateData ? n.Phone : null,
            })
            .ToListAsync(ct);

        Guid[] ids = [.. rows.Select(r => r.Id)];
        List<PlayerInCharge> links = await db.Set<GuardianLink>().PlayersInCharge(db.Set<Person>(), ids).ToListAsync(ct);
        ILookup<Guid, GuardianListPlayer> players = links.ToLookup(l => l.GuardianId, l => new GuardianListPlayer(l.FirstName, l.Relationship));

        List<GuardianListItem> items = [.. rows.Select(r => new GuardianListItem(
            r.Id, r.FirstName + " " + r.LastName, r.FirstName, r.LastName, r.DocumentType, r.DocumentNumber, r.Phone,
            players[r.Id].Count(), [.. players[r.Id]]))];
        return window.ToResult(items, total);
    }
}
