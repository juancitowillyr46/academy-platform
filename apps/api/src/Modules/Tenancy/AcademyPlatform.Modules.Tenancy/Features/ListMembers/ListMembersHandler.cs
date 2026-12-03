using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Tenancy.Features.ListMembers;

/// <summary>Names and emails come from <c>tenant_member_identities</c>: RLS hides other people's profiles and app_api cannot read auth.users.</summary>
public sealed class ListMembersHandler(AppDbContext db)
{
    private const int DefaultPageSize = 20;

    public async Task<PagedResult<MemberListItem>> Handle(int? page, int? pageSize, CancellationToken ct)
    {
        int size = Math.Clamp(pageSize ?? DefaultPageSize, 1, PagedResult<MemberListItem>.MaxPageSize);
        int number = Math.Clamp(page ?? 1, 1, int.MaxValue / size); // the offset must fit in an int
        int total = await db.Set<TenantMember>().CountAsync(ct);
        List<TenantMember> members = await db.Set<TenantMember>()
            .AsNoTracking()
            .OrderBy(m => m.JoinedAt).ThenBy(m => m.Id)
            .Skip((number - 1) * size).Take(size)
            .ToListAsync(ct);

        Guid[] users = [.. members.Select(m => m.UserId)];
        Dictionary<Guid, Identity> identities = await db.Database
            .SqlQuery<Identity>($"select user_id, full_name, email from public.tenant_member_identities({users})")
            .ToDictionaryAsync(i => i.UserId, ct);

        return PagedResult<MemberListItem>.Create(
            [.. members.Select(m => ToItem(m, identities.GetValueOrDefault(m.UserId)))], number, size, total);
    }

    private static MemberListItem ToItem(TenantMember member, Identity? identity) =>
        new(member.Id, identity?.FullName, identity?.Email, member.Role, member.Status, member.JoinedAt);

    internal sealed record Identity(Guid UserId, string? FullName, string? Email);
}
