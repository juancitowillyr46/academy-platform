using AcademyPlatform.Modules.Billing.Domain;
using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.CreateConcept;

public sealed class CreateConceptHandler(AppDbContext db)
{
    public Task<Result<ConceptResponse>> Handle(CreateConceptRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SerializableTransaction.RunRetryingConflictsAsync(db, () => CreateAsync(request, ct), ct);
    }

    private async Task<Result<ConceptResponse>> CreateAsync(CreateConceptRequest request, CancellationToken ct)
    {
        string name = request.Name!.Trim();
        string baseCode = ConceptCode.From(name);
        var concept = new BillingConcept
        {
            Id = Guid.CreateVersion7(),
            Code = ConceptCode.FirstFree(baseCode, await CodesOfConceptsNotDeletedAsync(baseCode, ct)),
            Name = name,
            Category = request.Category!.Value,
            BillingPeriod = request.BillingPeriod!.Value,
            DefaultPrice = request.DefaultPrice!.Value,
            IsActive = request.IsActive ?? true,
        };
        db.Add(concept);
        await db.SaveChangesAsync(ct);
        return ConceptResponse.From(concept);
    }

    private Task<List<string>> CodesOfConceptsNotDeletedAsync(string baseCode, CancellationToken ct) =>
        db.Set<BillingConcept>()
            .Where(c => c.Code == baseCode || c.Code.StartsWith(baseCode + "_"))
            .Select(c => c.Code)
            .ToListAsync(ct);
}
