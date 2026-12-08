using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.SearchPlayers;

// Kept on one line: a multi-line summary reaches the OpenAPI description with the build machine's line break,
// so the contract generated on Windows would never match the one generated in CI.
/// <summary><see cref="Age"/>: completed years today in the academy's time zone. <see cref="HasActiveConsent"/>: an unrevoked GENERAL consent; <c>null</c> for VIEWER, who cannot read consents (HU-02.15).</summary>
public sealed record PlayerListItem(Guid Id, string FullName, string FirstName, string LastName, DateOnly? BirthDate, int? Age, PlayerStatus Status, string? PrimaryGuardianName, bool? HasActiveConsent);
