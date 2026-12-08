using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.GetPlayer;

/// <summary>Documents, phones, emails, gender and league card are <c>null</c> for VIEWER (HU-02.20). <c>Age</c>: completed years today in the academy's time zone (HU-02.15).</summary>
/// <remarks><c>FirstName</c> and <c>LastName</c> fill the correction form (HU-02.16); <c>JoinedAt</c> is the date the player joined (HU-02.19). <c>OtherPositions</c> go in the order of the list (HU-02.05). <c>HasActiveConsent</c>: an unrevoked GENERAL consent, <c>null</c> for VIEWER (HU-02.21).</remarks>
public sealed record GetPlayerResponse(
    Guid Id,
    string FullName,
    string FirstName,
    string LastName,
    DateOnly? BirthDate,
    int? Age,
    DocumentType? DocumentType,
    string? DocumentNumber,
    string? Phone,
    string? Email,
    Gender? Gender,
    PlayerStatus Status,
    DateOnly JoinedAt,
    string? LeagueCardNumber,
    DominantFoot? DominantFoot,
    Position? PrimaryPosition,
    IReadOnlyList<Position> OtherPositions,
    bool? HasActiveConsent,
    IReadOnlyList<PlayerGuardian> Guardians,
    PlayerBalance Balance);

public sealed record PlayerGuardian(Guid Id, string FullName, string? Phone, Relationship Relationship, bool IsPrimary, bool ReceivesNotifications);

/// <summary>Always 0 until EP-05 (<c>v_charge_balances</c>).</summary>
public sealed record PlayerBalance(decimal Pending, decimal Overdue);
