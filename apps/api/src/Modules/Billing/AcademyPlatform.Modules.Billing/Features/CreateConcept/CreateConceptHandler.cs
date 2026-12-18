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
        string name = request.Name!.Trim();
        string baseCode = ConceptCode.From(name);
        for (int attempt = 1; ; attempt++)
        {
            List<string> taken = await CodesOfConceptsNotDeletedAsync(baseCode, ct);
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
            catch (DbUpdateException ex) when (attempt < MaxAttempts && AnotherRequestTookTheCode(ex))
            {
                db.ChangeTracker.Clear();
            }
        }
    }

    private Task<List<string>> CodesOfConceptsNotDeletedAsync(string baseCode, CancellationToken ct) =>
        db.Set<BillingConcept>()
            .Where(c => c.Code == baseCode || c.Code.StartsWith(baseCode + "_"))
            .Select(c => c.Code)
            .ToListAsync(ct);

    private static bool AnotherRequestTookTheCode(DbUpdateException ex) =>
        ex.GetBaseException() is DbException { SqlState: UniqueViolation };
}
