using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.Modules.Billing.Features.ChangeConcept;

/// <summary>Only what is sent changes; <c>null</c> means "not sent". The code never changes.</summary>
public sealed record ChangeConceptRequest(string? Name, ConceptCategory? Category, BillingPeriod? BillingPeriod, decimal? DefaultPrice, bool? IsActive);
