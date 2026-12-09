using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.DeleteConcept;

public sealed class DeleteConceptHandler(AppDbContext db)
{
    public async Task<Result> Handle(Guid conceptId, CancellationToken ct)
    {
        BillingConcept? concept = await db.Set<BillingConcept>().SingleOrDefaultAsync(c => c.Id == conceptId, ct);
        if (concept is null)
        {
            return ConceptErrors.NotFound;
        }

        db.Remove(concept); // soft delete
        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
