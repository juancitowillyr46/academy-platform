namespace AcademyPlatform.Modules.Tenancy.Features.GetTenant;

/// <summary>The academy as its owner or admin sees it (board 19, HU-01.10): <see cref="Slug"/> is its web address.</summary>
public sealed record GetTenantResponse(Guid Id, string Name, string Slug, string Timezone, string Currency);
