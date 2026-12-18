using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.Modules.Billing.Features;

/// <summary>A billing concept; the code is made by the API and never changes.</summary>
public sealed record ConceptResponse(Guid Id, string Code, string Name, ConceptCategory Category, BillingPeriod BillingPeriod, decimal DefaultPrice, bool IsActive)
{
    internal static ConceptResponse From(BillingConcept c) => new(c.Id, c.Code, c.Name, c.Category, c.BillingPeriod, c.DefaultPrice, c.IsActive);
}
