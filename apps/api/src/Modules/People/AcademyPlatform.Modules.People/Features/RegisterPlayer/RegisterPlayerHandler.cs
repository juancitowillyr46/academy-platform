using System.Data;
using System.Data.Common;
using AcademyPlatform.Modules.Billing.Contracts;
using AcademyPlatform.Modules.People.Domain;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AcademyPlatform.Modules.People.Features.RegisterPlayer;

public sealed class RegisterPlayerHandler(AppDbContext db, IAcademyClock clock, IEnrollPlayer enrollments)
{
    private const string UniqueViolation = "23505";
    private const string SerializationFailure = "40001";
    private const string DeadlockDetected = "40P01";
    private const int MaxAttempts = 5;

    private static readonly Error PlayerExists = new("DOCUMENT_ALREADY_EXISTS", "Jugador ya registrado", "Existe un jugador con ese documento.", StatusCodes.Status409Conflict);
    private static readonly Error GuardianNotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El acudiente no existe.", StatusCodes.Status404NotFound);
    private static readonly Error SamePerson = new("VALIDATION_ERROR", "Datos inválidos", "El jugador y el acudiente no pueden ser la misma persona.", StatusCodes.Status400BadRequest);
    private static readonly Error MinorGuardian = new("VALIDATION_ERROR", "Datos inválidos", "El acudiente debe ser mayor de edad.", StatusCodes.Status400BadRequest, "guardian.documentNumber");
    private static readonly Error JoinedBeforeBirth = new("VALIDATION_ERROR", "Datos inválidos", "La fecha de ingreso no puede ser anterior a la fecha de nacimiento.", StatusCodes.Status400BadRequest, "player.joinedAt");
    private static readonly Error PhoneRequired = new("GUARDIAN_PHONE_REQUIRED", "Falta el celular", "El acudiente necesita un celular.", StatusCodes.Status409Conflict);

    public async Task<Result<RegisterPlayerResponse>> Handle(RegisterPlayerRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        DateOnly today = await clock.TodayAsync(ct);
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                // Serializable, as enrolling is (HU-04.03). Without a commit nothing stays: everything or nothing.
                await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
                Result<RegisterPlayerResponse> result = await RegisterAsync(request, today, ct);
                if (result.IsSuccess)
                {
                    await transaction.CommitAsync(ct);
                }

                return result;
            }
            catch (Exception ex) when (attempt < MaxAttempts && ex.GetBaseException() is DbException { SqlState: UniqueViolation or SerializationFailure or DeadlockDetected })
            {
                // Another request is registering one of these people: read again and reuse it.
                // EF wraps a deadlock in InvalidOperationException, hence the base exception.
                db.ChangeTracker.Clear();
            }
        }
    }

    private async Task<Result<RegisterPlayerResponse>> RegisterAsync(RegisterPlayerRequest request, DateOnly today, CancellationToken ct)
    {
        PlayerData data = request.Player;
        Relationship relationship = request.Relationship!.Value; // the validator requires it
        Person? person = await FindAsync(data.DocumentType, data.DocumentNumber, ct);
        if (person is not null && await db.Set<Player>().AnyAsync(p => p.PersonId == person.Id, ct))
        {
            return PlayerExists;
        }

        bool isNewPlayerPerson = person is null;
        person ??= Add(data.FirstName, data.LastName, data.DocumentType, data.DocumentNumber);
        // Saved data is never replaced: only what is empty gets completed (HU-02.23).
        person.BirthDate ??= data.BirthDate;
        person.Gender ??= data.Gender;
        person.Phone ??= data.Phone;
        person.Email ??= data.Email;
        if (data.JoinedAt < person.BirthDate)
        {
            return JoinedBeforeBirth;
        }

        (Person? guardian, bool isNewGuardian) = relationship == Relationship.Self
            ? (person, isNewPlayerPerson)
            : await GuardianAsync(request.Guardian!, ct);
        if (guardian is null)
        {
            return GuardianNotFound;
        }

        if (relationship != Relationship.Self && guardian.Id == person.Id)
        {
            return SamePerson;
        }

        if (guardian.BirthDate is { } birthDate && !Age.IsAdult(birthDate, today))
        {
            return MinorGuardian;
        }

        if (guardian.Phone is null)
        {
            return isNewGuardian ? MissingPhone(relationship) : PhoneRequired;
        }

        bool isGuardian = await db.Set<Guardian>().AnyAsync(g => g.PersonId == guardian.Id, ct);
        bool phoneChanged = db.Entry(guardian).Property(p => p.Phone).OriginalValue != guardian.Phone;
        if ((!isGuardian || phoneChanged)
            && await db.Set<Person>().WithGuardianPhone(db.Set<Guardian>(), guardian.Phone, guardian.Id).AnyAsync(ct))
        {
            return PersonQueries.GuardianPhoneTaken with { Field = relationship == Relationship.Self ? "player.phone" : "guardian.phone" };
        }

        if (!isGuardian)
        {
            db.Add(new Guardian { PersonId = guardian.Id });
        }

        DateOnly joinedAt = data.JoinedAt ?? today;
        db.Add(new Player
        {
            PersonId = person.Id,
            JoinedAt = joinedAt,
            DominantFoot = data.DominantFoot,
            LeagueCardNumber = data.LeagueCardNumber?.ToUpperInvariant(),
        });
        AddPositions(person.Id, data);
        db.Add(new GuardianLink { GuardianId = guardian.Id, PlayerId = person.Id, Relationship = relationship, IsPrimary = true });
        await db.SaveChangesAsync(ct);

        Result<Guid> enrolled = await enrollments.EnrollAsync(person.Id, ChoiceOf(request.Enrollment), joinedAt, today, ct);
        if (!enrolled.IsSuccess)
        {
            Error error = enrolled.Error;
            return error.Field is null ? error : error with { Field = $"enrollment.{error.Field}" };
        }

        return new RegisterPlayerResponse(person.Id, guardian.Id, relationship, IsPrimary: true, enrolled.Value);
    }

    private static EnrollmentChoice? ChoiceOf(EnrollmentData? data) =>
        data is null ? null : new EnrollmentChoice(data.PackageId, data.Items?.Select(i => i?.ConceptId).ToList(), data.BillingDay, data.StartDate);

    // The phone sent completes a guardian without one, by id or by document.
    private async Task<(Person? Person, bool IsNew)> GuardianAsync(GuardianData data, CancellationToken ct)
    {
        if (data.ExistingGuardianId is { } id)
        {
            bool isGuardian = await db.Set<Guardian>().AnyAsync(g => g.PersonId == id, ct);
            Person? existing = isGuardian ? await db.Set<Person>().SingleOrDefaultAsync(p => p.Id == id, ct) : null;
            if (existing is not null)
            {
                existing.Phone ??= data.Phone;
            }

            return (existing, false);
        }

        Person? person = await FindAsync(data.DocumentType, data.DocumentNumber!, ct);
        bool isNew = person is null;
        person ??= Add(data.FirstName!, data.LastName!, data.DocumentType, data.DocumentNumber!);
        person.Phone ??= data.Phone;
        person.Email ??= data.Email;
        return (person, isNew);
    }

    private static Error MissingPhone(Relationship relationship) =>
        new("VALIDATION_ERROR", "Datos inválidos", "El celular del acudiente es obligatorio.", StatusCodes.Status400BadRequest,
            relationship == Relationship.Self ? "player.phone" : "guardian.phone");

    private void AddPositions(Guid playerId, PlayerData data)
    {
        if (data.PrimaryPosition is { } primary)
        {
            db.Add(new PlayerPosition { PlayerId = playerId, Position = primary, IsPrimary = true });
        }

        db.AddRange((data.OtherPositions ?? []).Select(p => new PlayerPosition { PlayerId = playerId, Position = p, IsPrimary = false }));
    }

    private Task<Person?> FindAsync(DocumentType? type, string number, CancellationToken ct) =>
        db.Set<Person>().WithDocument(type, number).SingleOrDefaultAsync(ct);

    private Person Add(string firstName, string lastName, DocumentType? type, string number)
    {
        var person = new Person
        {
            Id = Guid.CreateVersion7(),
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            DocumentType = type,
            DocumentNumber = PersonQueries.NormalizeDocument(number),
        };
        db.Add(person);
        return person;
    }
}
