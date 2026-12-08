using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.SearchGuardians;

/// <summary>Document and phone are <c>null</c> for VIEWER. <see cref="PlayersCount"/> and <see cref="Players"/>: the players in the guardian's charge, oldest first (HU-02.14).</summary>
public sealed record GuardianListItem(Guid Id, string FullName, string FirstName, string LastName, DocumentType? DocumentType, string? DocumentNumber, string? Phone, int PlayersCount, IReadOnlyList<GuardianListPlayer> Players);

/// <summary>Only what the row says about each player.</summary>
public sealed record GuardianListPlayer(string FirstName, Relationship Relationship);
