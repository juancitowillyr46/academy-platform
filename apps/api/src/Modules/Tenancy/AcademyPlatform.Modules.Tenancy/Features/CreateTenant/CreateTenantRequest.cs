using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.Modules.Tenancy.Features.CreateTenant;

public sealed record CreateTenantRequest(string Name, string? Slug, BusinessType? BusinessType, string OwnerEmail);
