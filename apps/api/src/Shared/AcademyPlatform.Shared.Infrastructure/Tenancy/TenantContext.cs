using AcademyPlatform.Shared.Contracts;

namespace AcademyPlatform.Shared.Infrastructure.Tenancy;

/// <summary>Context per request. Only the route filter (B3) sets it.</summary>
public sealed class TenantContext : ITenantContext
{
    public Guid? TenantId { get; private set; }

    public Guid? MemberId { get; private set; }

    public string? Role { get; private set; }

    internal void Set(Guid tenantId, Guid memberId, string role)
    {
        TenantId = tenantId;
        MemberId = memberId;
        Role = role;
    }
}
