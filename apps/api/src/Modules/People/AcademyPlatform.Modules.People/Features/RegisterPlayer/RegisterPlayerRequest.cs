using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.RegisterPlayer;

/// <summary>Without a guardian when the player is their own guardian (SELF).</summary>
public sealed record RegisterPlayerRequest(PlayerData Player, GuardianData? Guardian, Relationship? Relationship);

public sealed record PlayerData(string FirstName, string LastName, DateOnly? BirthDate, DocumentType? DocumentType, string DocumentNumber);

/// <summary>An existing guardian by id, or the data of a new one.</summary>
public sealed record GuardianData(
    Guid? ExistingGuardianId, string? FirstName, string? LastName, DocumentType? DocumentType, string? DocumentNumber, string? Phone, string? Email);
