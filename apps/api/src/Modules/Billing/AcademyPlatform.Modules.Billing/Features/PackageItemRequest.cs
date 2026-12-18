namespace AcademyPlatform.Modules.Billing.Features;

/// <summary>Empty price = list price; <c>Quantity</c> defaults to 1.</summary>
public sealed record PackageItemRequest(Guid? ConceptId, decimal? Price, int? PromoMonths, int? Quantity);
