using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.UpdatePlayer;

/// <summary>Player data owned by the academy; a <c>null</c> field does not change. <c>JoinedAt</c>: the date the player joined (HU-02.19). <c>PrimaryPosition</c> and <c>OtherPositions</c> go together and replace the positions; <c>null</c> and an empty list remove them (HU-02.05). <c>LeagueCardNumber</c>: saved in capitals (HU-02.20).</summary>
public sealed record UpdatePlayerRequest(PlayerStatus? Status, DateOnly? JoinedAt, Position? PrimaryPosition, IReadOnlyList<Position>? OtherPositions, DominantFoot? DominantFoot, string? LeagueCardNumber);
