using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.CorrectPerson;

public sealed record CorrectPersonResponse(
    Guid Id, string FirstName, string LastName, DocumentType? DocumentType, string? DocumentNumber, DateOnly? BirthDate, string? Phone, string? Email);
