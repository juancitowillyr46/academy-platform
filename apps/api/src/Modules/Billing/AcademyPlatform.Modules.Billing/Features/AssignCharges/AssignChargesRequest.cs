namespace AcademyPlatform.Modules.Billing.Features.AssignCharges;

/// <summary>Only for an enrollment without charges; the date and day replace the saved ones.</summary>
public sealed record AssignChargesRequest(Guid? PackageId, IReadOnlyList<ChosenConceptRequest>? Items, int? BillingDay, DateOnly? StartDate) : IChargeChoice;
