using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.Modules.Tenancy.Features.CreateTenant;

/// <summary>Uno de <paramref name="OwnerMemberId"/> y <paramref name="OwnerInvitationId"/> es nulo.</summary>
public sealed record CreateTenantResponse(
    Guid Id, string Name, string Slug, BusinessType BusinessType, TenantStatus Status, Guid? OwnerMemberId, Guid? OwnerInvitationId);
