using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.ChangePlayerStatus;

public sealed record ChangePlayerStatusRequest(PlayerStatus? Status);
