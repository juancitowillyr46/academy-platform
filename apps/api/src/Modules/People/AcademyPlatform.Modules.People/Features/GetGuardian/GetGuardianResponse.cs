using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.GetGuardian;

/// <summary>Document, phone and email are <c>null</c> for VIEWER. <see cref="Players"/>: the players in the guardian's charge, by name (HU-02.14).</summary>
public sealed record GetGuardianResponse(
    Guid Id,
    string FullName,
    string FirstName,
    string LastName,
    DocumentType? DocumentType,
    string? DocumentNumber,
    string? Phone,
    string? Email,
    IReadOnlyList<GuardianPlayer> Players);

public sealed record GuardianPlayer(Guid PlayerId, string FullName, Relationship Relationship, bool IsPrimary, bool ReceivesNotifications);
