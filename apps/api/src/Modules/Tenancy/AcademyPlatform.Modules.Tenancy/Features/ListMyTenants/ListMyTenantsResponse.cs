using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.Modules.Tenancy.Features.ListMyTenants;

public sealed record MyTenantResponse(Guid TenantId, string Name, string Slug, MemberRole Role, MyTenantBranding Branding);

/// <summary><paramref name="LogoUrl"/> is null until file storage is enabled.</summary>
public sealed record MyTenantBranding(string DisplayName, string? PrimaryColor, string? LogoUrl);
