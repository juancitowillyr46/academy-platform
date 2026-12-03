namespace AcademyPlatform.Shared.Contracts;

/// <summary>Authenticated user of the request. The only way modules know the user.</summary>
public interface ICurrentUser
{
    /// <summary>The token's <c>sub</c> claim; <c>null</c> if the request is not authenticated.</summary>
    public Guid? UserId { get; }
}
