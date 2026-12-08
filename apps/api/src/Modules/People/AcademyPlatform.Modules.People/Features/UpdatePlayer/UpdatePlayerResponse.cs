using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.UpdatePlayer;

public sealed record UpdatePlayerResponse(Guid Id, PlayerStatus Status);
