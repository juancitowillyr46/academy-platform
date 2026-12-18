using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.Modules.Billing.Domain;

/// <summary>The status of a charge that is not void, from what its confirmed allocations paid (HU-05.01).</summary>
public static class ChargeBalance
{
    public static ChargeStatus StatusFor(decimal amount, decimal paid) =>
        paid >= amount ? ChargeStatus.Paid : paid > 0 ? ChargeStatus.Partial : ChargeStatus.Pending;
}
