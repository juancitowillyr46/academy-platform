using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.ListConcepts;

public sealed class ListConceptsHandler(AppDbContext db)
{
    private const int DefaultPageSize = 20;

    public async Task<PagedResult<ConceptResponse>> Handle(int? page, int? pageSize, CancellationToken ct)
    {
        int size = Math.Clamp(pageSize ?? DefaultPageSize, 1, PagedResult<ConceptResponse>.MaxPageSize);
        int number = Math.Clamp(page ?? 1, 1, int.MaxValue / size); // the offset must fit in an int
        IQueryable<BillingConcept> concepts = db.Set<BillingConcept>();
        int total = await concepts.CountAsync(ct);
        List<BillingConcept> rows = await concepts.AsNoTracking()
            .OrderBy(c => SearchText.Normalize(c.Name)).ThenBy(c => c.Id)
            .Skip((number - 1) * size).Take(size)
            .ToListAsync(ct);
        return PagedResult<ConceptResponse>.Create([.. rows.Select(ConceptResponse.From)], number, size, total);
    }
}
