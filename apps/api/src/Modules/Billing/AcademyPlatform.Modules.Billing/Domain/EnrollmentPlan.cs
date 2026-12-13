using System.Globalization;
using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.Modules.Billing.Domain;

/// <summary>A concept chosen to enroll. <c>Price</c> and <c>PromoMonths</c> come from a package item; a loose concept has neither.</summary>
public sealed record PlanLine(Guid ConceptId, string Name, BillingPeriod BillingPeriod, decimal ListPrice, decimal? Price, int? PromoMonths, int Quantity);

/// <summary>Terms of a monthly item, copied at enrollment: <c>RegularPrice</c> is what follows the promotion.</summary>
public sealed record RecurringTerms(decimal Price, decimal? RegularPrice, string? PromoUntilPeriod, string? DiscountReason, string StartPeriod);

/// <summary>A charge born with the enrollment; <c>Recurring</c> is set only for monthly concepts.</summary>
public sealed record PlannedCharge(Guid ConceptId, string Description, string? Period, decimal Amount, DateOnly DueDate, RecurringTerms? Recurring);

/// <summary>What enrolling charges (HU-04.03): the first month in full and every one-time concept.</summary>
public static class EnrollmentPlan
{
    private const decimal MaxAmount = 9_999_999_999.99m; // numeric(12,2)

    private static readonly string[] Months =
        ["enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre"];

    /// <summary>
    /// One charge per line, in the same order, or <c>null</c> if an amount does not fit. <c>packageName</c> is the reason of a price
    /// that differs from the list price: only a package sets one.
    /// </summary>
    public static IReadOnlyList<PlannedCharge>? Build(IReadOnlyList<PlanLine> lines, DateOnly startDate, DateOnly today, string? packageName)
    {
        ArgumentNullException.ThrowIfNull(lines);
        DateOnly due = startDate > today ? startDate : today;
        string period = PeriodOf(startDate);
        var plan = new List<PlannedCharge>(lines.Count);
        foreach (PlanLine line in lines)
        {
            decimal amount = (line.Price ?? line.ListPrice) * line.Quantity;
            decimal list = line.ListPrice * line.Quantity;
            if (amount > MaxAmount || list > MaxAmount)
            {
                return null;
            }

            if (line.BillingPeriod == BillingPeriod.Once)
            {
                string description = line.Quantity > 1 ? string.Create(CultureInfo.InvariantCulture, $"{line.Name} (x{line.Quantity})") : line.Name;
                plan.Add(new PlannedCharge(line.ConceptId, description, null, amount, due, null));
                continue;
            }

            var terms = new RecurringTerms(
                amount,
                line.PromoMonths is null ? null : list,
                line.PromoMonths is { } months ? PeriodOf(startDate.AddMonths(months - 1)) : null,
                amount == list ? null : packageName,
                period);
            string month = string.Create(CultureInfo.InvariantCulture, $"{line.Name} {Months[startDate.Month - 1]} {startDate.Year}");
            plan.Add(new PlannedCharge(line.ConceptId, month, period, amount, due, terms));
        }

        return plan;
    }

    private static string PeriodOf(DateOnly date) => date.ToString("yyyy-MM", CultureInfo.InvariantCulture);
}
