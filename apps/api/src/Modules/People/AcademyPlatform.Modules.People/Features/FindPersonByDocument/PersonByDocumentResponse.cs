using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.FindPersonByDocument;

/// <summary>The adult with the exact document, and the adults with the same number under another type.</summary>
public sealed record PersonByDocumentResponse(FoundPerson? Exact, IReadOnlyList<FoundPerson> OtherTypes);

/// <summary><see cref="Players"/>: the players in their charge, oldest first.</summary>
public sealed record FoundPerson(Guid Id, string FirstName, string LastName, DocumentType? DocumentType, string? PhoneEnding, bool IsPlayer, bool IsGuardian, IReadOnlyList<FoundPersonPlayer> Players);

public sealed record FoundPersonPlayer(string FirstName, Relationship Relationship);
