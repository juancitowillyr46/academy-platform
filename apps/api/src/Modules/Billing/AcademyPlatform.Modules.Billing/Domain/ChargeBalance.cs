using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.Modules.Billing.Domain;

public static class ChargeBalance
{
    public static ChargeStatus StatusFor(decimal amount, decimal paid) =>
        paid >= amount ? ChargeStatus.Paid : paid > 0 ? ChargeStatus.Partial : ChargeStatus.Pending;
}
