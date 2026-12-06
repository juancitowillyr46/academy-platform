using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.GetPlayer;

/// <summary>Documents and phones are <c>null</c> for VIEWER. <c>Age</c>: completed years today in the academy's time zone (HU-02.15).</summary>
public sealed record GetPlayerResponse(
    Guid Id,
    string FullName,
    DateOnly? BirthDate,
    int? Age,
    DocumentType? DocumentType,
    string? DocumentNumber,
    PlayerStatus Status,
    IReadOnlyList<PlayerGuardian> Guardians,
    PlayerBalance Balance);

public sealed record PlayerGuardian(Guid Id, string FullName, string? Phone, Relationship Relationship, bool IsPrimary);

/// <summary>Always 0 until EP-05 (<c>v_charge_balances</c>).</summary>
public sealed record PlayerBalance(decimal Pending, decimal Overdue);
