namespace AcademyPlatform.Modules.Billing.Features.GetChargesSummary;

/// <summary>What the academy has overdue today, and how many responsible guardians owe it (HU-05.02).</summary>
public sealed record ChargesSummaryResponse(decimal Overdue, int OverdueGuardians);
