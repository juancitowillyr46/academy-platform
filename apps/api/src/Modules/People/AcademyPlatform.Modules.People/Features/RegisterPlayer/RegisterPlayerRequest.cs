using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.RegisterPlayer;

/// <summary>Without a guardian when the player is their own guardian (SELF).</summary>
public sealed record RegisterPlayerRequest(PlayerData Player, GuardianData? Guardian, Relationship? Relationship, EnrollmentData? Enrollment = null);

/// <summary>A package, loose concepts or neither (charges later). Omitted: from the joined date, billing day 5 (HU-04.11).</summary>
public sealed record EnrollmentData(Guid? PackageId, IReadOnlyList<EnrollmentItemData>? Items, int? BillingDay, DateOnly? StartDate);

/// <summary>A concept chosen one by one.</summary>
public sealed record EnrollmentItemData(Guid? ConceptId);

/// <summary>Everything after the document number is optional. <c>Phone</c> is required when the player is their own guardian and has none saved (HU-02.23).</summary>
public sealed record PlayerData(
    string FirstName, string LastName, DateOnly? BirthDate, DocumentType? DocumentType, string DocumentNumber,
    Gender? Gender = null, DateOnly? JoinedAt = null, string? Phone = null, string? Email = null,
    Position? PrimaryPosition = null, IReadOnlyList<Position>? OtherPositions = null, DominantFoot? DominantFoot = null, string? LeagueCardNumber = null);

/// <summary>An existing guardian by id, or the data of a new one. <c>Phone</c> goes in both cases: it completes a guardian saved without one (HU-02.23).</summary>
public sealed record GuardianData(
    Guid? ExistingGuardianId, string? FirstName, string? LastName, DocumentType? DocumentType, string? DocumentNumber, string? Phone, string? Email);
