namespace AcademyPlatform.Shared.Contracts;

/// <summary>Academia de la petición, validada por el filtro de ruta (B3). Todos los valores son <c>null</c> fuera de una ruta de academia.</summary>
public interface ITenantContext
{
    public Guid? TenantId { get; }

    public Guid? MemberId { get; }

    /// <summary>Código del rol de la membresía (<c>OWNER</c>, <c>ADMIN</c>, <c>STAFF</c>, <c>VIEWER</c>).</summary>
    public string? Role { get; }
}
