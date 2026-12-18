using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.CorrectPerson;

/// <summary>Only what is sent changes; <c>null</c> means "not sent". Nothing can be emptied.</summary>
public sealed record CorrectPersonRequest(
    string? FirstName,
    string? LastName,
    DocumentType? DocumentType,
    string? DocumentNumber,
    DateOnly? BirthDate,
    string? Phone,
    string? Email,
    Gender? Gender);
