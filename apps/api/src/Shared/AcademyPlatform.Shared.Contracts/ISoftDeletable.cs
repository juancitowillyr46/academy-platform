namespace AcademyPlatform.Shared.Contracts;

/// <summary>Entidad con borrado lógico (catálogos y personas, 5.2): un <c>Remove()</c> guarda <c>deleted_at</c>/<c>deleted_by</c> y el filtro <c>SoftDelete</c> la oculta.</summary>
public interface ISoftDeletable
{
    public DateTimeOffset? DeletedAt { get; set; }

    public Guid? DeletedBy { get; set; }
}
