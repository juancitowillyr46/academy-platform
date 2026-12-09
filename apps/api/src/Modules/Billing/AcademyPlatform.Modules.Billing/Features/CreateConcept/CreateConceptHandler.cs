using System.Data.Common;
using AcademyPlatform.Modules.Billing.Domain;
using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.CreateConcept;

public sealed class CreateConceptHandler(AppDbContext db)
{
    private const string UniqueViolation = "23505";
    private const int MaxAttempts = 5;

    public async Task<Result<ConceptResponse>> Handle(CreateConceptRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        string name = request.Name!.Trim(); // the validator requires every field but IsActive
        string baseCode = ConceptCode.From(name);
        for (int attempt = 1; ; attempt++)
        {
            // Only concepts that are not deleted hold a code (partial unique index).
            List<string> taken = await db.Set<BillingConcept>()
                .Where(c => c.Code == baseCode || c.Code.StartsWith(baseCode + "_"))
                .Select(c => c.Code)
                .ToListAsync(ct);
            var concept = new BillingConcept
            {
                Id = Guid.CreateVersion7(),
                Code = ConceptCode.FirstFree(baseCode, taken),
                Name = name,
                Category = request.Category!.Value,
                BillingPeriod = request.BillingPeriod!.Value,
                DefaultPrice = request.DefaultPrice!.Value,
                IsActive = request.IsActive ?? true,
            };
            db.Add(concept);
            try
            {
                await db.SaveChangesAsync(ct);
                return ConceptResponse.From(concept);
            }
            catch (DbUpdateException ex) when (attempt < MaxAttempts && ex.GetBaseException() is DbException { SqlState: UniqueViolation })
            {
                // Another request just took this code: read the codes again.
                db.ChangeTracker.Clear();
            }
        }
    }
}
