namespace AcademyPlatform.Shared.Contracts;

/// <summary>Academy-owned entity: it has the global <c>Tenant</c> filter and the <c>SaveChanges</c> interceptor assigns its <c>TenantId</c> (B4).</summary>
public interface ITenantEntity
{
    public Guid TenantId { get; set; }
}
