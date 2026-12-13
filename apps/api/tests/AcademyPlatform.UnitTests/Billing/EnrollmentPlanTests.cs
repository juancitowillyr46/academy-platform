using AcademyPlatform.Modules.Billing.Domain;
using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.UnitTests.Billing;

public class EnrollmentPlanTests
{
    private static readonly DateOnly Today = new(2027, 1, 10);

    // [Unit] HU-04.03, criterion 1: the promotional price, a fixed package price, the list price and the quantity.
    [Fact]
    public void Prices_are_copied_from_the_package()
    {
        PlanLine[] lines =
        [
            new(Guid.CreateVersion7(), "Mensualidad", BillingPeriod.Monthly, 80000, 60000, 3, 1),
            new(Guid.CreateVersion7(), "Transporte", BillingPeriod.Monthly, 30000, 25000, null, 2),
            new(Guid.CreateVersion7(), "Matrícula", BillingPeriod.Once, 50000, null, null, 1),
            new(Guid.CreateVersion7(), "Uniforme", BillingPeriod.Once, 120000, null, null, 2),
        ];

        IReadOnlyList<PlannedCharge> plan = EnrollmentPlan.Build(lines, new DateOnly(2027, 1, 15), Today, "Promo enero")!;

        Assert.Equal(new RecurringTerms(60000, 80000, "2027-03", "Promo enero", "2027-01"), plan[0].Recurring);
        Assert.Equal(new RecurringTerms(50000, null, null, "Promo enero", "2027-01"), plan[1].Recurring);
        Assert.Equal([60000m, 50000m, 50000m, 240000m], plan.Select(c => c.Amount));
        Assert.Equal(["Mensualidad enero 2027", "Transporte enero 2027", "Matrícula", "Uniforme (x2)"], plan.Select(c => c.Description));
        Assert.All(plan.Skip(2), c => Assert.Equal((null, null), (c.Recurring, c.Period)));
    }

    // [Unit] HU-04.03, criterion 3: the first period is the month of the start date; it is due then, or today if that already passed.
    [Theory]
    [InlineData("2027-01-01", "2027-01", "2027-01-10")]
    [InlineData("2027-01-10", "2027-01", "2027-01-10")]
    [InlineData("2027-02-20", "2027-02", "2027-02-20")]
    public void The_first_charge_is_due_on_the_start_date_or_today(string start, string period, string due)
    {
        PlanLine[] lines = [new(Guid.CreateVersion7(), "Mensualidad", BillingPeriod.Monthly, 80000, null, null, 1)];

        PlannedCharge charge = EnrollmentPlan.Build(lines, DateOnly.Parse(start, System.Globalization.CultureInfo.InvariantCulture), Today, null)![0];

        Assert.Equal((period, due, 80000m), (charge.Period, charge.DueDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), charge.Amount));
        Assert.Null(charge.Recurring!.DiscountReason);
    }

    // [Unit] HU-04.03: an amount that does not fit in numeric(12,2) has no plan.
    [Fact]
    public void An_amount_out_of_range_has_no_plan()
    {
        PlanLine[] lines = [new(Guid.CreateVersion7(), "Uniforme", BillingPeriod.Once, 9_999_999_999m, null, null, 2)];

        Assert.Null(EnrollmentPlan.Build(lines, Today, Today, null));
    }
}
