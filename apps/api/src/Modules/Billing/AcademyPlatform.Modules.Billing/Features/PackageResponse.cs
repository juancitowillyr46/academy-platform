using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features;

/// <summary>A concept inside a package; <c>Price</c> empty means the <c>ListPrice</c> of the concept.</summary>
public sealed record PackageItemResponse(Guid ConceptId, string ConceptName, BillingPeriod BillingPeriod, decimal? Price, decimal ListPrice, int? PromoMonths, int Quantity);

/// <summary>An enrollment package with its items, ordered by concept name.</summary>
public sealed record PackageResponse(Guid Id, string Name, string? Description, DateOnly? ValidFrom, DateOnly? ValidTo, bool IsActive, IReadOnlyList<PackageItemResponse> Items)
{
    internal static async Task<List<PackageResponse>> ForAsync(AppDbContext db, IReadOnlyList<EnrollmentPackage> packages, CancellationToken ct)
    {
        Guid[] ids = [.. packages.Select(p => p.Id)];
        var rows = await (
            from item in db.Set<PackageItem>()
            join concept in db.Set<BillingConcept>() on item.ConceptId equals concept.Id
            where ids.Contains(item.PackageId)
            orderby SearchText.Normalize(concept.Name), concept.Id
            select new
            {
                item.PackageId,
                Item = new PackageItemResponse(concept.Id, concept.Name, concept.BillingPeriod, item.Price, concept.DefaultPrice, item.PromoMonths, item.Quantity),
            }).ToListAsync(ct);
        ILookup<Guid, PackageItemResponse> items = rows.ToLookup(r => r.PackageId, r => r.Item);
        return [.. packages.Select(p => new PackageResponse(p.Id, p.Name, p.Description, p.ValidFrom, p.ValidTo, p.IsActive, [.. items[p.Id]]))];
    }
}
