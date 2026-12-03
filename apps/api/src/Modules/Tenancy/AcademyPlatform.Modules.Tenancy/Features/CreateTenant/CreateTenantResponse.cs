using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.Modules.Tenancy.Features.CreateTenant;

/// <summary>One of <paramref name="OwnerMemberId"/> and <paramref name="OwnerInvitationId"/> is null.</summary>
public sealed record CreateTenantResponse(
    Guid Id, string Name, string Slug, BusinessType BusinessType, TenantStatus Status, Guid? OwnerMemberId, Guid? OwnerInvitationId);
