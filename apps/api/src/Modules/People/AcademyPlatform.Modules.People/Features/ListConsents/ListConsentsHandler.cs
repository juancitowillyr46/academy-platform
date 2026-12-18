using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Paging;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.ListConsents;

public sealed class ListConsentsHandler(AppDbContext db)
{
    private static readonly Error MissingPerson = new("VALIDATION_ERROR", "Datos inválidos", "subjectPersonId es obligatorio.", StatusCodes.Status400BadRequest);
    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "La persona no existe.", StatusCodes.Status404NotFound);

    public async Task<Result<PagedResult<ConsentResponse>>> Handle(Guid? subjectPersonId, int? page, int? pageSize, CancellationToken ct)
    {
        if (subjectPersonId is null)
        {
            return MissingPerson;
        }

        if (!await db.Set<Person>().AnyAsync(p => p.Id == subjectPersonId, ct))
        {
            return NotFound;
        }

        var window = PageWindow.From(page, pageSize);
        IQueryable<DataConsent> consents = db.Set<DataConsent>().Where(c => c.SubjectPersonId == subjectPersonId);
        int total = await consents.CountAsync(ct);
        List<ConsentResponse> items = await consents
            .OrderByDescending(c => c.GrantedAt).ThenByDescending(c => c.Id)
            .Skip(window.Skip).Take(window.Size)
            .Select(c => new ConsentResponse(c.Id, c.SubjectPersonId, c.GrantedByPersonId, c.Purpose, c.PolicyVersion, c.Channel, c.GrantedAt, c.RevokedAt))
            .ToListAsync(ct);
        return window.ToResult(items, total);
    }
}
