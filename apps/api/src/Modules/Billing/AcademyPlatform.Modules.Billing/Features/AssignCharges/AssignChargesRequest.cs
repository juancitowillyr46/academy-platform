namespace AcademyPlatform.Modules.Billing.Features.AssignCharges;

/// <summary>A package or loose concepts for an enrollment that has no charges; the date and day replace the saved ones.</summary>
public sealed record AssignChargesRequest(Guid? PackageId, IReadOnlyList<ChosenConceptRequest>? Items, int? BillingDay, DateOnly? StartDate) : IChargeChoice;
