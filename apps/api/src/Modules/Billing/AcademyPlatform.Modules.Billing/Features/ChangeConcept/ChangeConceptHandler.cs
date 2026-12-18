using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.ChangeConcept;

public sealed class ChangeConceptHandler(AppDbContext db)
{
    public Task<Result<ConceptResponse>> Handle(Guid conceptId, ChangeConceptRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SerializableTransaction.RunRetryingConflictsAsync(db, () => ChangeAsync(conceptId, request, ct), ct);
    }

    private async Task<Result<ConceptResponse>> ChangeAsync(Guid conceptId, ChangeConceptRequest request, CancellationToken ct)
    {
        BillingConcept? concept = await db.Set<BillingConcept>().SingleOrDefaultAsync(c => c.Id == conceptId, ct);
        if (concept is null)
        {
            return ConceptErrors.NotFound;
        }

        if (request.BillingPeriod is { } period && period != concept.BillingPeriod && await db.IsConceptInUseAsync(conceptId, ct))
        {
            return ConceptErrors.InUse;
        }

        concept.Name = request.Name?.Trim() ?? concept.Name;
        concept.Category = request.Category ?? concept.Category;
        concept.BillingPeriod = request.BillingPeriod ?? concept.BillingPeriod;
        concept.DefaultPrice = request.DefaultPrice ?? concept.DefaultPrice;
        concept.IsActive = request.IsActive ?? concept.IsActive;
        await db.SaveChangesAsync(ct);
        return ConceptResponse.From(concept);
    }
}
