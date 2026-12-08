using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.UpdatePlayer;

/// <summary>Player data owned by the academy; a <c>null</c> field does not change. <c>JoinedAt</c>: the date the player joined the academy (HU-02.19).</summary>
public sealed record UpdatePlayerRequest(PlayerStatus? Status, DateOnly? JoinedAt);
