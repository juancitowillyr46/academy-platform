using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.SearchPlayers;

public sealed record PlayerListItem(Guid Id, string FullName, DateOnly? BirthDate, PlayerStatus Status, string? PrimaryGuardianName);
