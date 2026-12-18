namespace AcademyPlatform.Modules.Billing.Features.GetChargesSummary;

public sealed record ChargesSummaryResponse(decimal Overdue, int OverdueGuardians);
