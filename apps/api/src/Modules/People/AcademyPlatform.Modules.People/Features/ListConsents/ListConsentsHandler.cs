using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Paging;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.ListConsents;

public sealed class ListConsentsHandler(AppDbContext db)
{
    private const int DefaultPageSize = 20;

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

        int size = Math.Clamp(pageSize ?? DefaultPageSize, 1, PagedResult<ConsentResponse>.MaxPageSize);
        int number = Math.Clamp(page ?? 1, 1, int.MaxValue / size); // the offset must fit in an int
        IQueryable<DataConsent> consents = db.Set<DataConsent>().Where(c => c.SubjectPersonId == subjectPersonId);
        int total = await consents.CountAsync(ct);
        List<ConsentResponse> items = await consents
            .OrderByDescending(c => c.GrantedAt).ThenByDescending(c => c.Id)
            .Skip((number - 1) * size).Take(size)
            .Select(c => new ConsentResponse(c.Id, c.SubjectPersonId, c.GrantedByPersonId, c.Purpose, c.PolicyVersion, c.Channel, c.GrantedAt, c.RevokedAt))
            .ToListAsync(ct);
        return PagedResult<ConsentResponse>.Create(items, number, size, total);
    }
}
