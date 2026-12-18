using AcademyPlatform.Modules.Billing.Contracts;
using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.GetPlayer;

/// <summary>Documents, phones, emails, gender and league card are <c>null</c> for VIEWER. <c>Age</c>: completed years today in the academy's time zone.</summary>
/// <remarks><c>FirstName</c> and <c>LastName</c> fill the correction form; <c>JoinedAt</c> is the date the player joined. <c>OtherPositions</c> go in the order of the list. <c>HasActiveConsent</c>: an unrevoked GENERAL consent, <c>null</c> for VIEWER. <c>Balance</c>: what the player owes, <c>null</c> for VIEWER.</remarks>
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
    PlayerBalance? Balance);

public sealed record PlayerGuardian(Guid Id, string FullName, string? Phone, Relationship Relationship, bool IsPrimary, bool ReceivesNotifications);
