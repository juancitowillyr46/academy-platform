using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.Modules.Billing.Features.CreateConcept;

/// <summary><c>IsActive</c> defaults to true.</summary>
public sealed record CreateConceptRequest(string? Name, ConceptCategory? Category, BillingPeriod? BillingPeriod, decimal? DefaultPrice, bool? IsActive);
