using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.FindPersonByDocument;

/// <summary>The adult with the exact document, and the adults with the same number under another type (HU-04.12).</summary>
public sealed record PersonByDocumentResponse(FoundPerson? Exact, IReadOnlyList<FoundPerson> OtherTypes);

/// <summary>An adult of the academy. <see cref="Players"/>: the players in their charge, oldest first.</summary>
public sealed record FoundPerson(Guid Id, string FirstName, string LastName, DocumentType? DocumentType, string? PhoneEnding, bool IsPlayer, bool IsGuardian, IReadOnlyList<FoundPersonPlayer> Players);

/// <summary>Only what the card says about each player.</summary>
public sealed record FoundPersonPlayer(string FirstName, Relationship Relationship);
