namespace AcademyPlatform.Modules.Billing.Features.GetChargesSummary;

/// <summary>What the academy has overdue today, and how many responsible guardians owe it.</summary>
public sealed record ChargesSummaryResponse(decimal Overdue, int OverdueGuardians);
