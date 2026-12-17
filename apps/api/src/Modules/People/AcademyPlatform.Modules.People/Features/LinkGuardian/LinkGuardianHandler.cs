using System.Data;
using System.Data.Common;
using AcademyPlatform.Modules.People.Domain;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AcademyPlatform.Modules.People.Features.LinkGuardian;

public sealed class LinkGuardianHandler(AppDbContext db, IAcademyClock clock)
{
    private const string UniqueViolation = "23505";
    private const string SerializationFailure = "40001";
    private const int MaxAttempts = 5;

    private static readonly Error PlayerNotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El jugador no existe.", StatusCodes.Status404NotFound);
    private static readonly Error GuardianNotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El acudiente no existe.", StatusCodes.Status404NotFound);
    private static readonly Error SamePerson = new("VALIDATION_ERROR", "Datos inválidos", "El jugador y el acudiente no pueden ser la misma persona.", StatusCodes.Status400BadRequest);
    private static readonly Error MinorGuardian = new("VALIDATION_ERROR", "Datos inválidos", "El acudiente debe ser mayor de edad.", StatusCodes.Status400BadRequest, "documentNumber");
    private static readonly Error AlreadyLinked = new("GUARDIAN_ALREADY_LINKED", "Acudiente ya vinculado", "Esa persona ya es acudiente del jugador.", StatusCodes.Status409Conflict);
    private static readonly Error PhoneRequired = new("GUARDIAN_PHONE_REQUIRED", "Falta el celular", "El acudiente necesita un celular.", StatusCodes.Status409Conflict);

    private static readonly Error MissingPhone = new("VALIDATION_ERROR", "Datos inválidos", "El celular del acudiente es obligatorio.", StatusCodes.Status400BadRequest, "phone");

    public async Task<Result<LinkGuardianResponse>> Handle(Guid playerId, LinkGuardianRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        DateOnly today = await clock.TodayAsync(ct);
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await LinkAsync(playerId, request, today, ct);
            }
            catch (Exception ex) when (attempt < MaxAttempts && ex.GetBaseException() is DbException { SqlState: UniqueViolation or SerializationFailure })
            {
                // Another request just saved this person or this link, or deleted the player or the guardian: read again.
                db.ChangeTracker.Clear();
            }
        }
    }

    // One SaveChanges: everything or nothing. Serializable: deleting the player or the guardian at the same time (HU-02.11) makes one of them retry.
    private async Task<Result<LinkGuardianResponse>> LinkAsync(Guid playerId, LinkGuardianRequest request, DateOnly today, CancellationToken ct)
    {
        await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        if (!await db.Set<Player>().AnyAsync(p => p.PersonId == playerId, ct))
        {
            return PlayerNotFound;
        }

        Person? person = await GuardianAsync(request, ct);
        if (person is null)
        {
            return GuardianNotFound;
        }

        if (person.Id == playerId)
        {
            return SamePerson;
        }

        if (person.BirthDate is { } birthDate && !Age.IsAdult(birthDate, today))
        {
            return MinorGuardian;
        }

        if (await db.Set<GuardianLink>().AnyAsync(l => l.GuardianId == person.Id && l.PlayerId == playerId, ct))
        {
            return AlreadyLinked;
        }

        bool isGuardian = await db.Set<Guardian>().AnyAsync(g => g.PersonId == person.Id, ct);
        if (!isGuardian)
        {
            // Saved data is never replaced; an empty phone of who was not a guardian yet gets completed (HU-04.12).
            // Nothing is saved if a check below fails.
            person.Phone ??= request.Phone;
            db.Add(new Guardian { PersonId = person.Id });
        }

        // Legacy guardians without a phone must complete it before being linked (HU-02.24).
        if (string.IsNullOrEmpty(person.Phone))
        {
            return isGuardian ? PhoneRequired : MissingPhone;
        }

        if (!isGuardian && await db.Set<Person>().WithGuardianPhone(db.Set<Guardian>(), person.Phone, person.Id).AnyAsync(ct))
        {
            return PersonQueries.GuardianPhoneTaken;
        }

        var link = new GuardianLink
        {
            GuardianId = person.Id,
            PlayerId = playerId,
            Relationship = request.Relationship!.Value, // the validator requires it
            IsPrimary = false,
            ReceivesNotifications = request.ReceivesNotifications ?? true,
        };
        db.Add(link);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return new LinkGuardianResponse(playerId, person.Id, link.Relationship, link.IsPrimary, link.ReceivesNotifications);
    }

    private async Task<Person?> GuardianAsync(LinkGuardianRequest request, CancellationToken ct)
    {
        if (request.ExistingGuardianId is { } id)
        {
            bool isGuardian = await db.Set<Guardian>().AnyAsync(g => g.PersonId == id, ct);
            return isGuardian ? await db.Set<Person>().SingleOrDefaultAsync(p => p.Id == id, ct) : null;
        }

        Person? person = await db.Set<Person>().WithDocument(request.DocumentType, request.DocumentNumber!).SingleOrDefaultAsync(ct);
        if (person is null)
        {
            person = new Person
            {
                Id = Guid.CreateVersion7(),
                FirstName = request.FirstName!.Trim(),
                LastName = request.LastName!.Trim(),
                DocumentType = request.DocumentType,
                DocumentNumber = PersonQueries.NormalizeDocument(request.DocumentNumber!),
                Phone = request.Phone,
                Email = request.Email,
            };
            db.Add(person);
        }

        return person;
    }
}
