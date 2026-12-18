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

namespace AcademyPlatform.Modules.People.Features.ChangeGuardianLink;

public sealed class ChangeGuardianLinkHandler(AppDbContext db, IAcademyClock clock)
{
    private const string UniqueViolation = "23505";
    private const string SerializationFailure = "40001";
    private const int MaxAttempts = 5;

    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El acudiente no está vinculado a ese jugador.", StatusCodes.Status404NotFound);
    private static readonly Error SelfLink = new("VALIDATION_ERROR", "Datos inválidos", "El parentesco de quien es su propio acudiente no se cambia.", StatusCodes.Status400BadRequest);
    private static readonly Error MinorGuardian = new("VALIDATION_ERROR", "Datos inválidos", "El acudiente principal debe ser mayor de edad.", StatusCodes.Status400BadRequest);
    private static readonly Error PhoneRequired = new("GUARDIAN_PHONE_REQUIRED", "Falta el celular", "Para recibir los avisos de pago, el acudiente necesita un celular.", StatusCodes.Status409Conflict);

    public async Task<Result<ChangeGuardianLinkResponse>> Handle(Guid playerId, Guid guardianId, ChangeGuardianLinkRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        DateOnly today = await clock.TodayAsync(ct);
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await ChangeAsync(playerId, guardianId, request, today, ct);
            }
            catch (Exception ex) when (attempt < MaxAttempts && ex.GetBaseException() is DbException { SqlState: UniqueViolation or SerializationFailure })
            {
                db.ChangeTracker.Clear();
            }
        }
    }

    private async Task<Result<ChangeGuardianLinkResponse>> ChangeAsync(Guid playerId, Guid guardianId, ChangeGuardianLinkRequest request, DateOnly today, CancellationToken ct)
    {
        await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        List<GuardianLink> links = await db.Set<GuardianLink>().Where(l => l.PlayerId == playerId).ToListAsync(ct);
        GuardianLink? link = links.SingleOrDefault(l => l.GuardianId == guardianId);
        if (link is null)
        {
            return NotFound;
        }

        if (request.Relationship is not null && link.Relationship == Relationship.Self)
        {
            return SelfLink;
        }

        bool startsReceivingNoticesByPhone = request.ReceivesNotifications is true && !link.ReceivesNotifications;
        if (startsReceivingNoticesByPhone && !await HasPhoneAsync(guardianId, ct))
        {
            return PhoneRequired;
        }

        if (request.IsPrimary is true && !link.IsPrimary)
        {
            DateOnly? birthDate = await db.Set<Person>().Where(p => p.Id == guardianId).Select(p => p.BirthDate).SingleAsync(ct);
            if (birthDate is { } date && !Age.IsAdult(date, today))
            {
                return MinorGuardian;
            }

            await SaveWithoutPrimaryAsync(links, ct);
            link.IsPrimary = true;
        }

        link.Relationship = request.Relationship ?? link.Relationship;
        link.ReceivesNotifications = request.ReceivesNotifications ?? link.ReceivesNotifications;
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return new ChangeGuardianLinkResponse(playerId, guardianId, link.Relationship, link.IsPrimary, link.ReceivesNotifications);
    }

    private async Task<bool> HasPhoneAsync(Guid personId, CancellationToken ct) =>
        !string.IsNullOrEmpty(await db.Set<Person>().Where(p => p.Id == personId).Select(p => p.Phone).SingleAsync(ct));

    private async Task SaveWithoutPrimaryAsync(List<GuardianLink> links, CancellationToken ct)
    {
        foreach (GuardianLink previous in links.Where(l => l.IsPrimary))
        {
            previous.IsPrimary = false;
        }

        await db.SaveChangesAsync(ct);
    }
}
