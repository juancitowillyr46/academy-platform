using System.Data.Common;
using AcademyPlatform.Modules.People.Domain;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.RegisterPlayer;

public sealed class RegisterPlayerHandler(AppDbContext db, IAcademyClock clock)
{
    private const string UniqueViolation = "23505";
    private const string DeadlockDetected = "40P01";
    private const int MaxAttempts = 5;

    private static readonly Error PlayerExists = new("DOCUMENT_ALREADY_EXISTS", "Jugador ya registrado", "Ya hay un jugador con ese documento.", StatusCodes.Status409Conflict);
    private static readonly Error GuardianNotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El acudiente no existe.", StatusCodes.Status404NotFound);
    private static readonly Error SamePerson = new("VALIDATION_ERROR", "Datos inválidos", "El jugador y el acudiente no pueden ser la misma persona.", StatusCodes.Status400BadRequest);
    private static readonly Error MinorGuardian = new("VALIDATION_ERROR", "Datos inválidos", "El acudiente debe ser mayor de edad.", StatusCodes.Status400BadRequest);

    public async Task<Result<RegisterPlayerResponse>> Handle(RegisterPlayerRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        DateOnly today = await clock.TodayAsync(ct);
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await RegisterAsync(request, today, ct);
            }
            catch (Exception ex) when (attempt < MaxAttempts && ex.GetBaseException() is DbException { SqlState: UniqueViolation or DeadlockDetected })
            {
                // Another request is registering one of these people: read again and reuse it.
                // EF wraps a deadlock in InvalidOperationException, hence the base exception.
                db.ChangeTracker.Clear();
            }
        }
    }

    // One SaveChanges: everything or nothing.
    private async Task<Result<RegisterPlayerResponse>> RegisterAsync(RegisterPlayerRequest request, DateOnly today, CancellationToken ct)
    {
        PlayerData data = request.Player;
        Relationship relationship = request.Relationship!.Value; // the validator requires it
        Person? person = await FindAsync(data.DocumentType, data.DocumentNumber, ct);
        if (person is not null && await db.Set<Player>().AnyAsync(p => p.PersonId == person.Id, ct))
        {
            return PlayerExists;
        }

        person ??= Add(data.FirstName, data.LastName, data.DocumentType, data.DocumentNumber);
        person.BirthDate ??= data.BirthDate;

        Person? guardian = relationship == Relationship.Self ? person : await GuardianAsync(request.Guardian!, ct);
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

        if (!await db.Set<Guardian>().AnyAsync(g => g.PersonId == guardian.Id, ct))
        {
            db.Add(new Guardian { PersonId = guardian.Id });
        }

        db.Add(new Player { PersonId = person.Id, JoinedAt = today });
        db.Add(new GuardianLink { GuardianId = guardian.Id, PlayerId = person.Id, Relationship = relationship, IsPrimary = true });
        await db.SaveChangesAsync(ct);
        return new RegisterPlayerResponse(person.Id, guardian.Id, relationship, IsPrimary: true);
    }

    private async Task<Person?> GuardianAsync(GuardianData data, CancellationToken ct)
    {
        if (data.ExistingGuardianId is { } id)
        {
            bool isGuardian = await db.Set<Guardian>().AnyAsync(g => g.PersonId == id, ct);
            return isGuardian ? await db.Set<Person>().SingleOrDefaultAsync(p => p.Id == id, ct) : null;
        }

        Person? person = await FindAsync(data.DocumentType, data.DocumentNumber!, ct);
        if (person is null)
        {
            person = Add(data.FirstName!, data.LastName!, data.DocumentType, data.DocumentNumber!);
            person.Phone = data.Phone;
            person.Email = data.Email;
        }

        return person;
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
