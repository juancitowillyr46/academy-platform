using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.SearchPlayers;

/// <summary><see cref="Age"/>: completed years today in the academy's time zone. <see cref="HasActiveConsent"/>: an unrevoked GENERAL consent; <c>null</c> for VIEWER, who cannot read consents.</summary>
public sealed record PlayerListItem(Guid Id, string FullName, string FirstName, string LastName, DateOnly? BirthDate, int? Age, PlayerStatus Status, string? PrimaryGuardianName, bool? HasActiveConsent);
