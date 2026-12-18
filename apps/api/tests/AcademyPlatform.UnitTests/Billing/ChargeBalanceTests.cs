using AcademyPlatform.Modules.Billing.Domain;
using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.UnitTests.Billing;

[Trait("Category", "Unit")]
public sealed class ChargeBalanceTests
{
    // [Unit] HU-05.01, criterion 5: the status of a charge follows what was paid of it.
    [Theory]
    [InlineData(120000, 0, ChargeStatus.Pending)]
    [InlineData(120000, 60000, ChargeStatus.Partial)]
    [InlineData(120000, 119999.99, ChargeStatus.Partial)]
    [InlineData(120000, 120000, ChargeStatus.Paid)]
    [InlineData(0, 0, ChargeStatus.Paid)]
    public void The_status_follows_the_allocations(decimal amount, decimal paid, ChargeStatus status) =>
        Assert.Equal(status, ChargeBalance.StatusFor(amount, paid));
}
