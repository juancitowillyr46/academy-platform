using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Kernel.Results;

namespace AcademyPlatform.Modules.Billing.Domain;

/// <summary>Item rules that need the stored concepts (HU-04.02); they answer like a validation error, naming the field.</summary>
public static class PackageItemPolicy
{
    /// <param name="items">Concept and promo months of each item, in the order of the request.</param>
    /// <param name="periods">Billing period of the concepts of the academy that exist among the ones requested.</param>
    public static Error? Check(IReadOnlyList<(Guid ConceptId, int? PromoMonths)> items, IReadOnlyDictionary<Guid, BillingPeriod> periods)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(periods);
        for (int i = 0; i < items.Count; i++)
        {
            if (!periods.TryGetValue(items[i].ConceptId, out BillingPeriod period))
            {
                return Invalid($"items[{i}].conceptId", "El concepto no existe.");
            }

            if (items[i].PromoMonths is not null && period != BillingPeriod.Monthly)
            {
                return Invalid($"items[{i}].promoMonths", "Los meses de promoción solo aplican a conceptos mensuales.");
            }
        }

        return null;
    }

    private static Error Invalid(string field, string detail) => new("VALIDATION_ERROR", "Datos inválidos", detail, 400, field);
}
