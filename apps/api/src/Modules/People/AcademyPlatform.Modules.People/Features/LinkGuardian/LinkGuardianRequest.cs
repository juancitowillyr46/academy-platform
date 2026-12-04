using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.LinkGuardian;

/// <summary>An existing guardian by id, or the data of a new one. Notifications are on unless turned off.</summary>
public sealed record LinkGuardianRequest(
    Guid? ExistingGuardianId,
    string? FirstName,
    string? LastName,
    DocumentType? DocumentType,
    string? DocumentNumber,
    string? Phone,
    string? Email,
    Relationship? Relationship,
    bool? ReceivesNotifications);
