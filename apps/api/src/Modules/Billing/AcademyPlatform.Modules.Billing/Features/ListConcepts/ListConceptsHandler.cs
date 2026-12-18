using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.ListConcepts;

public sealed class ListConceptsHandler(AppDbContext db)
{
    public async Task<PagedResult<ConceptResponse>> Handle(int? page, int? pageSize, CancellationToken ct)
    {
        var window = PageWindow.From(page, pageSize);
        IQueryable<BillingConcept> concepts = db.Set<BillingConcept>();
        int total = await concepts.CountAsync(ct);
        List<BillingConcept> rows = await concepts.AsNoTracking()
            .OrderBy(c => SearchText.Normalize(c.Name)).ThenBy(c => c.Id)
            .Skip(window.Skip).Take(window.Size)
            .ToListAsync(ct);
        return window.ToResult([.. rows.Select(ConceptResponse.From)], total);
    }
}
