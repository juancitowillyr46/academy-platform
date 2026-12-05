using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.SearchPlayers;

/// <summary>
/// <see cref="Age"/>: completed years today in the academy's time zone. <see cref="HasActiveConsent"/>: an unrevoked GENERAL consent;
/// <c>null</c> for VIEWER, who cannot read consents (HU-02.15).
/// </summary>
public sealed record PlayerListItem(Guid Id, string FullName, DateOnly? BirthDate, int? Age, PlayerStatus Status, string? PrimaryGuardianName, bool? HasActiveConsent);
