namespace AcademyPlatform.Modules.Billing.Features.GetChargesSummary;

/// <summary>What the academy has overdue, how many responsible guardians owe it, and the date of today in the academy's time zone.</summary>
public sealed record ChargesSummaryResponse(decimal Overdue, int OverdueGuardians, DateOnly Today);
