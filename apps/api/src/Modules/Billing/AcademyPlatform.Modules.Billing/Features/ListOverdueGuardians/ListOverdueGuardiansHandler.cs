using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.People.Contracts;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.ListOverdueGuardians;

public sealed class ListOverdueGuardiansHandler(AppDbContext db, IPlayerDirectory people, IAcademyClock clock)
{
    public async Task<PagedResult<OverdueGuardianListItem>> Handle(int? page, int? pageSize, CancellationToken ct)
    {
        IQueryable<ChargeWithBalance> overdue = db.Set<ChargeWithBalance>().Overdue(await clock.TodayAsync(ct));
        var guardians = overdue
            .GroupBy(c => c.ResponsibleGuardianId)
            .Select(g => new { Id = g.Key, Overdue = g.Sum(c => c.Balance), OldestDueDate = g.Min(c => c.DueDate) });

        var window = PageWindow.From(page, pageSize);
        int total = await guardians.CountAsync(ct);
        var rows = await guardians
            .OrderByDescending(g => g.Overdue).ThenBy(g => g.Id)
            .Skip(window.Skip).Take(window.Size)
            .ToListAsync(ct);

        Guid[] ids = [.. rows.Select(g => g.Id)];
        var charges = await overdue
            .Where(c => ids.Contains(c.ResponsibleGuardianId) && c.PlayerId != null)
            .OrderBy(c => c.DueDate).ThenBy(c => c.Id)
            .Select(c => new { GuardianId = c.ResponsibleGuardianId, PlayerId = c.PlayerId!.Value, c.Category })
            .ToListAsync(ct);
        IReadOnlyDictionary<Guid, PersonName> names = await people.NamesAsync([.. ids.Union(charges.Select(c => c.PlayerId))], ct);

        ILookup<Guid, OverduePlayer> players = charges
            .GroupBy(c => new { c.GuardianId, c.PlayerId })
            .ToLookup(g => g.Key.GuardianId, g => new OverduePlayer(g.Key.PlayerId, names.GetValueOrDefault(g.Key.PlayerId)?.FirstName, [.. g.Select(c => c.Category)]));
        return window.ToResult(
            [.. rows.Select(g => new OverdueGuardianListItem(g.Id, names.GetValueOrDefault(g.Id)?.FullName, g.Overdue, g.OldestDueDate, [.. players[g.Id]]))], total);
    }
}
