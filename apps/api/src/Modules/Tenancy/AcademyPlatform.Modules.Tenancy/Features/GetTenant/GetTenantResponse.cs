namespace AcademyPlatform.Modules.Tenancy.Features.GetTenant;

/// <summary><see cref="Slug"/> is its web address.</summary>
public sealed record GetTenantResponse(Guid Id, string Name, string Slug, string Timezone, string Currency);
