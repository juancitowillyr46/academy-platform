using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Paging;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Tenancy.Features.ListInvitations;

public sealed class ListInvitationsHandler(AppDbContext db)
{
    private const int DefaultPageSize = 20;

    private static readonly Error InvalidStatus = new("VALIDATION_ERROR", "Datos inválidos", "El único estado permitido es PENDING.", StatusCodes.Status400BadRequest);

    public async Task<Result<PagedResult<InvitationListItem>>> Handle(string? status, int? page, int? pageSize, CancellationToken ct)
    {
        if (status is not (null or "PENDING"))
        {
            return InvalidStatus;
        }

        int size = Math.Clamp(pageSize ?? DefaultPageSize, 1, PagedResult<InvitationListItem>.MaxPageSize);
        int number = Math.Clamp(page ?? 1, 1, int.MaxValue / size); // the offset must fit in an int
        DateTimeOffset now = DateTimeOffset.UtcNow;
        IQueryable<TenantInvitation> pending = db.Set<TenantInvitation>()
            .Where(i => i.AcceptedAt == null && i.RevokedAt == null && i.ExpiresAt > now);

        int total = await pending.CountAsync(ct);
        List<InvitationListItem> items = await pending
            .OrderByDescending(i => i.ExpiresAt).ThenBy(i => i.Id)
            .Skip((number - 1) * size).Take(size)
            .Select(i => new InvitationListItem(i.Id, i.Email, i.Role, i.ExpiresAt))
            .ToListAsync(ct);
        return PagedResult<InvitationListItem>.Create(items, number, size, total);
    }
}
