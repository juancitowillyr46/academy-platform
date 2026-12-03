using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Tenancy.Features.ListMyTenants;

/// <summary>Lists with the function <c>list_my_tenants</c>: with no academy in the route, RLS blocks reading with EF.</summary>
public sealed class ListMyTenantsHandler(AppDbContext db)
{
    public async Task<IReadOnlyList<MyTenantResponse>> Handle(CancellationToken ct)
    {
        List<Row> rows = await db.Database
            .SqlQuery<Row>($"select tenant_id, name, slug, role, display_name, primary_color from public.list_my_tenants()")
            .ToListAsync(ct);

        return [.. rows.Select(r => new MyTenantResponse(r.TenantId, r.Name, r.Slug, ToRole(r.Role), new MyTenantBranding(r.DisplayName, r.PrimaryColor, null)))];
    }

    private static MemberRole ToRole(string code) => Enum.GetValues<MemberRole>().Single(r => UpperSnake.ToCode(r.ToString()) == code);

    internal sealed record Row(Guid TenantId, string Name, string Slug, string Role, string DisplayName, string? PrimaryColor);
}
