using AcademyPlatform.Modules.Billing.Domain;
using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features;

internal static class PackageWriter
{
    public static string? Optional(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    /// <summary>Leaves the package with exactly these items, or returns why it cannot. Nothing is saved.</summary>
    public static async Task<Error?> SetItemsAsync(this AppDbContext db, Guid packageId, IReadOnlyList<PackageItemRequest> requested, CancellationToken ct)
    {
        Guid[] ids = [.. requested.Select(i => i.ConceptId!.Value)]; // the validator requires it
        // Only concepts of this academy that are not deleted (query filters).
        Dictionary<Guid, BillingPeriod> periods = await db.Set<BillingConcept>()
            .Where(c => ids.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, c => c.BillingPeriod, ct);
        if (PackageItemPolicy.Check([.. requested.Select(i => (i.ConceptId!.Value, i.PromoMonths))], periods) is { } error)
        {
            return error;
        }

        List<PackageItem> current = await db.Set<PackageItem>().Where(i => i.PackageId == packageId).ToListAsync(ct);
        db.RemoveRange(current.Where(i => !ids.Contains(i.ConceptId)));
        foreach (PackageItemRequest wanted in requested)
        {
            PackageItem? item = current.Find(i => i.ConceptId == wanted.ConceptId);
            if (item is null)
            {
                item = new PackageItem { PackageId = packageId, ConceptId = wanted.ConceptId!.Value };
                db.Add(item);
            }

            item.Price = wanted.Price;
            item.PromoMonths = (short?)wanted.PromoMonths;
            item.Quantity = (short)(wanted.Quantity ?? 1);
        }

        return null;
    }
}
