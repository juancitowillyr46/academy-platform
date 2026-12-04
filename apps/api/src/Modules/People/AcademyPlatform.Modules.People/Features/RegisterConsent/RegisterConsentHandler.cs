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

namespace AcademyPlatform.Modules.People.Features.RegisterConsent;

public sealed class RegisterConsentHandler(AppDbContext db, IAcademyClock clock)
{
    private const string UniqueViolation = "23505";
    private const string SerializationFailure = "40001";
    private const int MaxAttempts = 5;

    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "La persona no existe.", StatusCodes.Status404NotFound);
    private static readonly Error NotLinked = new("GUARDIAN_NOT_LINKED", "No puede autorizar", "Por un menor autoriza su acudiente vinculado; un adulto autoriza por sí mismo.", StatusCodes.Status409Conflict);
    private static readonly Error AlreadyExists = new("CONSENT_ALREADY_EXISTS", "Autorización vigente", "Esa autorización ya está registrada y vigente.", StatusCodes.Status409Conflict);

    public async Task<Result<ConsentResponse>> Handle(RegisterConsentRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await RegisterAsync(request, ct);
            }
            catch (Exception ex) when (attempt < MaxAttempts && ex.GetBaseException() is DbException { SqlState: SerializationFailure })
            {
                // The link was removed (HU-02.09) or another consent was saved in between: read again.
                db.ChangeTracker.Clear();
            }
        }
    }

    // Serializable: unlinking the guardian at the same time (also serializable) makes one of them retry, so no consent outlives its link.
    private async Task<Result<ConsentResponse>> RegisterAsync(RegisterConsentRequest request, CancellationToken ct)
    {
        await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        Person? subject = await FindAsync(request.SubjectPersonId, ct);
        Person? grantor = await FindAsync(request.GrantedByPersonId, ct);
        if (subject is null || grantor is null)
        {
            return NotFound;
        }

        if (!await CanGrantAsync(grantor, subject, ct))
        {
            return NotLinked;
        }

        var consent = new DataConsent
        {
            Id = Guid.CreateVersion7(),
            SubjectPersonId = subject.Id,
            GrantedByPersonId = grantor.Id,
            Purpose = request.Purpose!.Value, // the validator requires it
            PolicyVersion = request.PolicyVersion,
            Channel = request.Channel!.Value, // the validator requires it
            GrantedAt = DateTimeOffset.UtcNow,
        };
        db.Add(consent);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is DbException { SqlState: UniqueViolation })
        {
            return AlreadyExists;
        }

        await transaction.CommitAsync(ct);

        return new ConsentResponse(
            consent.Id, consent.SubjectPersonId, consent.GrantedByPersonId, consent.Purpose, consent.PolicyVersion, consent.Channel, consent.GrantedAt, consent.RevokedAt);
    }

    // Without a birth date, a person counts as an adult.
    private async Task<bool> CanGrantAsync(Person grantor, Person subject, CancellationToken ct)
    {
        DateOnly today = await clock.TodayAsync(ct);
        if (!IsMinor(subject, today))
        {
            return grantor.Id == subject.Id;
        }

        return !IsMinor(grantor, today)
            && await db.Set<GuardianLink>().AnyAsync(l => l.GuardianId == grantor.Id && l.PlayerId == subject.Id, ct);
    }

    private static bool IsMinor(Person person, DateOnly today) => person.BirthDate is { } birthDate && !Age.IsAdult(birthDate, today);

    private Task<Person?> FindAsync(Guid? id, CancellationToken ct) => db.Set<Person>().AsNoTracking().SingleOrDefaultAsync(p => p.Id == id, ct);
}
