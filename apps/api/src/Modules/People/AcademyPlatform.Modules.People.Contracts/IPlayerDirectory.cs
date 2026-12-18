namespace AcademyPlatform.Modules.People.Contracts;

public interface IPlayerDirectory
{
    /// <summary><c>null</c> if the academy has no such player, or it is deleted.</summary>
    public Task<DirectoryPlayer?> FindAsync(Guid playerId, CancellationToken ct);

    /// <summary>The players the guardian is linked to, primary or not; <c>null</c> if the academy has no such guardian, or it is deleted.</summary>
    public Task<IReadOnlyList<Guid>?> PlayersOfGuardianAsync(Guid guardianId, CancellationToken ct);

    /// <summary>The names of these people of the academy, also the deleted ones: what a record shows of them.</summary>
    public Task<IReadOnlyDictionary<Guid, PersonName>> NamesAsync(IReadOnlyCollection<Guid> personIds, CancellationToken ct);

    /// <summary>Type and number («CC 52123456») of a person of the academy, also a deleted one; <c>null</c> without a document.</summary>
    public Task<string?> DocumentAsync(Guid personId, CancellationToken ct);
}

public sealed record DirectoryPlayer(bool IsActive, Guid PrimaryGuardianId);

public sealed record PersonName(string FirstName, string LastName)
{
    public string FullName => $"{FirstName} {LastName}";
}
