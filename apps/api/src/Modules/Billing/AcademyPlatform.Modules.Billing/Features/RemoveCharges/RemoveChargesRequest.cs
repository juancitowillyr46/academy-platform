namespace AcademyPlatform.Modules.Billing.Features.RemoveCharges;

/// <summary>Why the charges of the enrollment are voided.</summary>
public sealed record RemoveChargesRequest(string? Reason);
