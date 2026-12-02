namespace AcademyPlatform.Shared.Contracts;

/// <summary>Entidad de una academia: tiene filtro global <c>Tenant</c> y su <c>TenantId</c> lo asigna el interceptor de <c>SaveChanges</c> (B4).</summary>
public interface ITenantEntity
{
    public Guid TenantId { get; set; }
}
