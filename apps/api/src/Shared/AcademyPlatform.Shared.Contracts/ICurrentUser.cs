namespace AcademyPlatform.Shared.Contracts;

/// <summary>Usuario autenticado de la petición. Única forma en que los módulos conocen al usuario.</summary>
public interface ICurrentUser
{
    /// <summary>Claim <c>sub</c> del token; <c>null</c> si la petición no está autenticada.</summary>
    public Guid? UserId { get; }
}
