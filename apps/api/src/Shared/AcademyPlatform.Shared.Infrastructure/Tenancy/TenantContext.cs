using AcademyPlatform.Shared.Contracts;

namespace AcademyPlatform.Shared.Infrastructure.Tenancy;

/// <summary>Contexto por petición. Solo el filtro de ruta (B3) lo fija.</summary>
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
