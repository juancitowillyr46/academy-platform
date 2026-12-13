namespace AcademyPlatform.Modules.Billing.Features.EnrollPlayer;

/// <summary>Neither <c>PackageId</c> nor <c>Items</c>: enrolled without charges, assigned later.</summary>
public sealed record EnrollPlayerRequest(Guid? PlayerId, Guid? PackageId, IReadOnlyList<ChosenConceptRequest>? Items, int? BillingDay, DateOnly? StartDate) : IChargeChoice;
