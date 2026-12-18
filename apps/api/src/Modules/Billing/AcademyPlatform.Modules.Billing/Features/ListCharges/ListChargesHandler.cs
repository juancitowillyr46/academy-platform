using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.People.Contracts;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Paging;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.ListCharges;

public sealed class ListChargesHandler(AppDbContext db, IPlayerDirectory people, IAcademyClock clock)
{
    private static readonly Error InvalidStatus =
        new("VALIDATION_ERROR", "Datos inválidos", "status tiene un valor desconocido.", StatusCodes.Status400BadRequest, "status");
    private static readonly Dictionary<string, ChargeStatus> StatusByCode =
        Enum.GetValues<ChargeStatus>().ToDictionary(s => UpperSnake.ToCode(s.ToString()), StringComparer.Ordinal);

    public async Task<Result<PagedResult<ChargeListItem>>> Handle(
        Guid? playerId, Guid? guardianId, string? status, bool? overdue, bool? newestFirst, int? page, int? pageSize, CancellationToken ct)
    {
        string[] codes = string.IsNullOrWhiteSpace(status) ? [] : status.Split(',');
        if (!codes.All(StatusByCode.ContainsKey))
        {
            return InvalidStatus;
        }

        if (await PersonFilter.CheckAsync(people, playerId, guardianId, ct) is { } invalidPerson)
        {
            return invalidPerson;
        }

        DateOnly today = await clock.TodayAsync(ct);
        IQueryable<ChargeWithBalance> charges = Filter(playerId, guardianId, [.. codes.Select(c => StatusByCode[c])]);
        if (overdue == true)
        {
            charges = charges.Overdue(today);
        }

        var window = PageWindow.From(page, pageSize);
        int total = await charges.CountAsync(ct);
        IOrderedQueryable<ChargeWithBalance> byDueDate = newestFirst == true ? charges.OrderByDescending(c => c.DueDate) : charges.OrderBy(c => c.DueDate);
        List<ChargeWithBalance> rows = await byDueDate
            .ThenBy(c => c.Description).ThenBy(c => c.Id)
            .Skip(window.Skip).Take(window.Size)
            .ToListAsync(ct);

        IReadOnlyDictionary<Guid, PersonName> names = await people.NamesAsync([.. rows.Select(c => c.PlayerId).OfType<Guid>().Distinct()], ct);
        return window.ToResult([.. rows.Select(c => Item(c, c.IsOverdue(today), names))], total);
    }

    private IQueryable<ChargeWithBalance> Filter(Guid? playerId, Guid? guardianId, ChargeStatus[] statuses)
    {
        IQueryable<ChargeWithBalance> charges = db.Set<ChargeWithBalance>();
        charges = statuses.Length == 0 ? charges.Owed() : charges.Where(c => statuses.Contains(c.Status));
        if (playerId is not null)
        {
            charges = charges.Where(c => c.PlayerId == playerId);
        }

        return guardianId is null ? charges : charges.Where(c => c.ResponsibleGuardianId == guardianId);
    }

    private static ChargeListItem Item(ChargeWithBalance charge, bool isOverdue, IReadOnlyDictionary<Guid, PersonName> names) => new(
        Id: charge.Id,
        PlayerId: charge.PlayerId,
        PlayerName: charge.PlayerId is { } player ? names.GetValueOrDefault(player)?.FullName : null,
        ResponsibleGuardianId: charge.ResponsibleGuardianId,
        Description: charge.Description,
        Category: charge.Category,
        Period: charge.Period,
        Amount: charge.Amount,
        Paid: charge.Paid,
        Balance: charge.Balance,
        DueDate: charge.DueDate,
        PaidOn: charge.PaidOn,
        Status: charge.Status,
        IsOverdue: isOverdue);
}
