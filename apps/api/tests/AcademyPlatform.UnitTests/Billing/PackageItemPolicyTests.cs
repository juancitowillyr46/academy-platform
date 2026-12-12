using AcademyPlatform.Modules.Billing.Domain;
using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Kernel.Results;

namespace AcademyPlatform.UnitTests.Billing;

public class PackageItemPolicyTests
{
    // [Unit] HU-04.02, criterion 2.
    [Fact]
    public void Promo_months_only_apply_to_monthly_concepts()
    {
        Guid monthly = Guid.CreateVersion7(), once = Guid.CreateVersion7();
        var periods = new Dictionary<Guid, BillingPeriod> { [monthly] = BillingPeriod.Monthly, [once] = BillingPeriod.Once };

        Assert.Null(PackageItemPolicy.Check([(monthly, 3), (once, null)], periods));
        Error error = PackageItemPolicy.Check([(monthly, 3), (once, 1)], periods)!;
        Assert.Equal(("VALIDATION_ERROR", 400, "items[1].promoMonths"), (error.Code, error.Status, error.Field));
        Assert.Equal("items[0].conceptId", PackageItemPolicy.Check([(Guid.CreateVersion7(), null)], periods)!.Field);
    }
}
