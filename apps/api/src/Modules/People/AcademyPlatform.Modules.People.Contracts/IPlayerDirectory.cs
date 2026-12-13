namespace AcademyPlatform.Modules.People.Contracts;

/// <summary>What another module needs to know about a player of the academy (HU-04.03).</summary>
public interface IPlayerDirectory
{
    /// <summary><c>null</c> if the academy has no such player, or it is deleted.</summary>
    public Task<DirectoryPlayer?> FindAsync(Guid playerId, CancellationToken ct);
}

/// <summary>Whether the player is ACTIVE, and who answers for them now.</summary>
public sealed record DirectoryPlayer(bool IsActive, Guid PrimaryGuardianId);
