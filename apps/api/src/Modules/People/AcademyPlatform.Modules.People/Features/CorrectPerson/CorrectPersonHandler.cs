using System.Data.Common;
using AcademyPlatform.Modules.People.Domain;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.CorrectPerson;

public sealed class CorrectPersonHandler(AppDbContext db, IAcademyClock clock)
{
    private const string UniqueViolation = "23505";

    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El jugador o acudiente no existe.", StatusCodes.Status404NotFound);
    private static readonly Error DocumentTaken = new("DOCUMENT_ALREADY_EXISTS", "Documento ya registrado", "Ya hay otra persona con ese documento.", StatusCodes.Status409Conflict);
    private static readonly Error BornAfterJoining = new("VALIDATION_ERROR", "Datos inválidos", "La fecha de nacimiento no puede ser posterior a la fecha de ingreso.", StatusCodes.Status400BadRequest, "birthDate");
    private static readonly Error MustBeAdult = new("PERSON_MUST_BE_ADULT", "Debe ser mayor de edad", "Es acudiente o dio autorizaciones: su fecha de nacimiento no puede volverlo menor de edad.", StatusCodes.Status409Conflict);

    public Task<Result<CorrectPersonResponse>> Handle(Guid personId, CorrectPersonRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SerializableTransaction.RunRetryingConflictsAsync(db, () => CorrectAsync(personId, request, ct), ct);
    }

    private async Task<Result<CorrectPersonResponse>> CorrectAsync(Guid personId, CorrectPersonRequest request, CancellationToken ct)
    {
        bool isGuardian = await db.Set<Guardian>().AnyAsync(g => g.PersonId == personId, ct);
        DateOnly? joinedAt = await db.Set<Player>().Where(p => p.PersonId == personId).Select(p => (DateOnly?)p.JoinedAt).SingleOrDefaultAsync(ct);
        Person? person = isGuardian || joinedAt is not null ? await db.Set<Person>().SingleOrDefaultAsync(p => p.Id == personId, ct) : null;
        if (person is null)
        {
            return NotFound;
        }

        if (request.BirthDate > joinedAt)
        {
            return BornAfterJoining;
        }

        if (request.BirthDate is { } birthDate && birthDate != person.BirthDate && !Age.IsAdult(birthDate, await clock.TodayAsync(ct))
            && await HasDutiesOnlyForAdultsAsync(personId, ct))
        {
            return MustBeAdult;
        }

        if (isGuardian && request.Phone is { } phone && phone != person.Phone
            && await db.Set<Person>().WithGuardianPhone(db.Set<Guardian>(), phone, personId).AnyAsync(ct))
        {
            return PersonQueries.GuardianPhoneTaken;
        }

        person.FirstName = request.FirstName?.Trim() ?? person.FirstName;
        person.LastName = request.LastName?.Trim() ?? person.LastName;
        person.DocumentType = request.DocumentType ?? person.DocumentType;
        person.DocumentNumber = request.DocumentNumber is { } number ? PersonQueries.NormalizeDocument(number) : person.DocumentNumber;
        person.BirthDate = request.BirthDate ?? person.BirthDate;
        person.Phone = request.Phone ?? person.Phone;
        person.Email = request.Email ?? person.Email;
        person.Gender = request.Gender ?? person.Gender;
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is DbException { SqlState: UniqueViolation })
        {
            return DocumentTaken;
        }

        return new CorrectPersonResponse(person.Id, person.FirstName, person.LastName, person.DocumentType, person.DocumentNumber, person.BirthDate, person.Phone, person.Email);
    }

    private async Task<bool> HasDutiesOnlyForAdultsAsync(Guid personId, CancellationToken ct) =>
        await IsGuardianOfAnyPlayerAsync(personId, ct) || await GaveActiveConsentAsync(personId, ct);

    private Task<bool> IsGuardianOfAnyPlayerAsync(Guid personId, CancellationToken ct) =>
        db.Set<GuardianLink>().AnyAsync(l => l.GuardianId == personId, ct);

    private Task<bool> GaveActiveConsentAsync(Guid personId, CancellationToken ct) =>
        db.Set<DataConsent>().AnyAsync(c => c.GrantedByPersonId == personId && c.RevokedAt == null, ct);
}
