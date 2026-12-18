using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.DeleteConcept;

public sealed class DeleteConceptHandler(AppDbContext db)
{
    public Task<Result> Handle(Guid conceptId, CancellationToken ct) => SerializableTransaction.RunRetryingConflictsAsync(db, () => DeleteAsync(conceptId, ct), ct);

    private async Task<Result> DeleteAsync(Guid conceptId, CancellationToken ct)
    {
        BillingConcept? concept = await db.Set<BillingConcept>().SingleOrDefaultAsync(c => c.Id == conceptId, ct);
        if (concept is null)
        {
            return ConceptErrors.NotFound;
        }

        if (await db.IsConceptInUseAsync(conceptId, ct))
        {
            return ConceptErrors.InUse;
        }

        db.Remove(concept);
        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
