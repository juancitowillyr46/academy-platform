namespace AcademyPlatform.Modules.Billing.Features;

/// <summary>A concept of a package. Empty price = list price; <c>Quantity</c> defaults to 1.</summary>
public sealed record PackageItemRequest(Guid? ConceptId, decimal? Price, int? PromoMonths, int? Quantity);
