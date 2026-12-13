using AcademyPlatform.Modules.Billing.Contracts;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Paging;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.SearchPlayers;

public sealed class SearchPlayersHandler(AppDbContext db, ITenantContext tenant, IAcademyClock clock, IPlayerCharges charges)
{
    private const int DefaultPageSize = 20;

    private static readonly Error InvalidSearch = new("VALIDATION_ERROR", "Datos inválidos", "search admite hasta 100 caracteres, sin caracteres de control.", StatusCodes.Status400BadRequest);
    private static readonly Error InvalidStatus = new("VALIDATION_ERROR", "Datos inválidos", "status tiene un valor desconocido.", StatusCodes.Status400BadRequest);
    private static readonly Error FilterNotAllowed = new("INSUFFICIENT_ROLE", "Permiso insuficiente", "No tienes permiso para esta acción.", StatusCodes.Status403Forbidden);
    private static readonly Dictionary<string, PlayerStatus> StatusByCode = Enum.GetValues<PlayerStatus>().ToDictionary(s => UpperSnake.ToCode(s.ToString()), StringComparer.Ordinal);

    public async Task<Result<PagedResult<PlayerListItem>>> Handle(string? search, string? status, bool? withoutConsent, bool? withoutCharges, int? page, int? pageSize, CancellationToken ct)
    {
        if (PersonSearch.IsInvalid(search))
        {
            return InvalidSearch;
        }

        string[] codes = string.IsNullOrWhiteSpace(status) ? [] : status.Split(',');
        if (!codes.All(StatusByCode.ContainsKey))
        {
            return InvalidStatus;
        }

        // VIEWER cannot read consents nor charges (RLS): it gets no value and cannot filter by them (HU-02.15, HU-04.10).
        bool showConsent = PrivateData.IsVisible(tenant);
        if ((withoutConsent == true || withoutCharges == true) && !showConsent)
        {
            return FilterNotAllowed;
        }

        IQueryable<Player> filtered = db.Set<Player>();
        if (withoutConsent == true)
        {
            filtered = filtered.Where(p => !db.Set<DataConsent>().Any(c => c.SubjectPersonId == p.PersonId && c.Purpose == ConsentPurpose.General && c.RevokedAt == null));
        }

        if (withoutCharges == true)
        {
            // Only who can be charged: active players, whatever the status asked (HU-04.10).
            IReadOnlyList<Guid> charged = await charges.PlayersWithChargesAsync(ct);
            filtered = filtered.Where(p => p.Status == PlayerStatus.Active && !charged.Contains(p.PersonId));
        }

        if (codes.Length > 0)
        {
            PlayerStatus[] statuses = [.. codes.Select(c => StatusByCode[c])];
            filtered = filtered.Where(p => statuses.Contains(p.Status));
        }

        IQueryable<Person> matches = db.Set<Person>().Matching(search, PrivateData.IsVisible(tenant));
        var players = filtered.Join(matches, p => p.PersonId, n => n.Id, (p, n) => new { Player = p, Person = n });

        int size = Math.Clamp(pageSize ?? DefaultPageSize, 1, PagedResult<PlayerListItem>.MaxPageSize);
        int number = Math.Clamp(page ?? 1, 1, int.MaxValue / size); // the offset must fit in an int
        int total = await players.CountAsync(ct);
        DateOnly today = await clock.TodayAsync(ct);
        var rows = await players
            .OrderBy(x => SearchText.Normalize(x.Person.LastName)).ThenBy(x => SearchText.Normalize(x.Person.FirstName)).ThenBy(x => x.Person.Id)
            .Skip((number - 1) * size).Take(size)
            .Select(x => new
            {
                x.Person.Id,
                FullName = x.Person.FirstName + " " + x.Person.LastName,
                x.Person.FirstName,
                x.Person.LastName,
                x.Person.BirthDate,
                x.Player.Status,
                PrimaryGuardianName = db.Set<GuardianLink>().Where(l => l.PlayerId == x.Person.Id && l.IsPrimary)
                    .Join(db.Set<Person>(), l => l.GuardianId, g => g.Id, (l, g) => g.FirstName + " " + g.LastName)
                    .FirstOrDefault(),
                HasActiveConsent = showConsent
                    ? db.Set<DataConsent>().Any(c => c.SubjectPersonId == x.Person.Id && c.Purpose == ConsentPurpose.General && c.RevokedAt == null)
                    : (bool?)null,
            })
            .ToListAsync(ct);
        List<PlayerListItem> items = [.. rows.Select(r => new PlayerListItem(
            r.Id, r.FullName, r.FirstName, r.LastName, r.BirthDate, PlayerAge.On(r.BirthDate, today), r.Status, r.PrimaryGuardianName, r.HasActiveConsent))];
        return PagedResult<PlayerListItem>.Create(items, number, size, total);
    }
}
