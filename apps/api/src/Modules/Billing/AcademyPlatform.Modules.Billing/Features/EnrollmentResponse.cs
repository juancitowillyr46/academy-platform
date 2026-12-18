using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features;

/// <summary>A monthly concept of the enrollment with the prices agreed.</summary>
public sealed record RecurringItemResponse(Guid Id, Guid ConceptId, string Name, decimal Price, decimal? RegularPrice, string? PromoUntilPeriod);

/// <summary>A charge of the enrollment.</summary>
public sealed record ChargeResponse(Guid Id, string Description, decimal Amount, DateOnly DueDate, ChargeStatus Status);

/// <summary>The enrollment of a player, without what was voided. <see cref="Concepts"/>: the names of what is charged.</summary>
public sealed record EnrollmentResponse(
    Guid Id, Guid PlayerId, EnrollmentStatus Status, DateOnly StartDate, int BillingDay, Guid? PackageId, string? PackageName,
    IReadOnlyList<RecurringItemResponse> RecurringItems, IReadOnlyList<ChargeResponse> Charges, IReadOnlyList<string> Concepts)
{
    internal static async Task<EnrollmentResponse> ForAsync(AppDbContext db, Enrollment e, CancellationToken ct)
    {
        // A deleted package or concept still names what was agreed: only the soft-delete filter is off, never the tenant one.
        string? packageName = e.PackageId is null
            ? null
            : await db.Set<EnrollmentPackage>().IgnoreQueryFilters(["SoftDelete"]).Where(p => p.Id == e.PackageId).Select(p => p.Name).SingleAsync(ct);
        var items = await db.Set<EnrollmentItem>()
            .Where(i => i.EnrollmentId == e.Id && i.VoidedAt == null)
            .Join(db.Set<BillingConcept>().IgnoreQueryFilters(["SoftDelete"]), i => i.ConceptId, c => c.Id, (i, c) => new { Item = i, c.Name })
            .OrderBy(x => SearchText.Normalize(x.Name)).ThenBy(x => x.Item.Id)
            .ToListAsync(ct);
        var charged = await db.Set<Charge>()
            .Where(c => c.EnrollmentId == e.Id && c.Status != ChargeStatus.Void)
            .OrderBy(c => c.DueDate).ThenBy(c => SearchText.Normalize(c.Description)).ThenBy(c => c.Id)
            .Select(c => new { c.ConceptId, Charge = new ChargeResponse(c.Id, c.Description, c.Amount, c.DueDate, c.Status) })
            .ToListAsync(ct);
        // Each concept once, whether it is charged monthly, once or both. A deleted concept keeps its name.
        Guid[] conceptIds = [.. items.Select(x => x.Item.ConceptId), .. charged.Select(x => x.ConceptId)];
        List<string> concepts = await db.Set<BillingConcept>().IgnoreQueryFilters(["SoftDelete"])
            .Where(k => conceptIds.Contains(k.Id))
            .OrderBy(k => SearchText.Normalize(k.Name)).ThenBy(k => k.Id)
            .Select(k => k.Name)
            .ToListAsync(ct);
        return new EnrollmentResponse(e.Id, e.PlayerId, e.Status, e.StartDate, e.BillingDay, e.PackageId, packageName,
            [.. items.Select(x => new RecurringItemResponse(x.Item.Id, x.Item.ConceptId, x.Name, x.Item.Price, x.Item.RegularPrice, x.Item.PromoUntilPeriod))],
            [.. charged.Select(x => x.Charge)], concepts);
    }
}
