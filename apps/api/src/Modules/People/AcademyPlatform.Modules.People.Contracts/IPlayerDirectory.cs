namespace AcademyPlatform.Modules.People.Contracts;

/// <summary>What another module needs to know about the players and guardians of the academy (HU-04.03, HU-05.01).</summary>
public interface IPlayerDirectory
{
    /// <summary><c>null</c> if the academy has no such player, or it is deleted.</summary>
    public Task<DirectoryPlayer?> FindAsync(Guid playerId, CancellationToken ct);

    /// <summary>The players the guardian is linked to, primary or not; <c>null</c> if the academy has no such guardian, or it is deleted.</summary>
    public Task<IReadOnlyList<Guid>?> PlayersOfGuardianAsync(Guid guardianId, CancellationToken ct);

    /// <summary>The names of these people of the academy, also the deleted ones: what a record shows of them.</summary>
    public Task<IReadOnlyDictionary<Guid, PersonName>> NamesAsync(IReadOnlyCollection<Guid> personIds, CancellationToken ct);
}

/// <summary>Whether the player is ACTIVE, and who answers for them now.</summary>
public sealed record DirectoryPlayer(bool IsActive, Guid PrimaryGuardianId);

public sealed record PersonName(string FirstName, string LastName)
{
    public string FullName => $"{FirstName} {LastName}";
}
