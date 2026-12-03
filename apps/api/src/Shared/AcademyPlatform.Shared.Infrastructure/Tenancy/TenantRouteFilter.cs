using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Shared.Infrastructure.Tenancy;

/// <summary>
/// Barrier B3: checks that the user is an ACTIVE member of the academy in the route and publishes <see cref="ITenantContext"/>.
/// Non-member, DISABLED member and missing academy cannot be told apart (404).
/// </summary>
internal sealed class TenantRouteFilter(AppDbContext db, ICurrentUser currentUser, TenantContext tenantContext) : IEndpointFilter
{
    internal const string RouteKey = "tenantId";

    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El recurso solicitado no existe.", StatusCodes.Status404NotFound);
    private static readonly Error Suspended = new("TENANT_SUSPENDED", "Academia suspendida", "La academia está suspendida.", StatusCodes.Status403Forbidden);

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);
        HttpContext http = context.HttpContext;

        if (!Guid.TryParse(http.Request.RouteValues[RouteKey]?.ToString(), out Guid tenantId) || currentUser.UserId is null)
        {
            return NotFound.ToProblem();
        }

        TenantAccess? access = (await db.Database
            .SqlQuery<TenantAccess>($"""
                select tenant_status, member_id, member_role, member_status
                from public.resolve_tenant_access({tenantId})
                """)
            .ToListAsync(http.RequestAborted)).FirstOrDefault();

        if (access is not { MemberId: Guid memberId, MemberRole: string role, MemberStatus: "ACTIVE" })
        {
            return NotFound.ToProblem();
        }

        if (access.TenantStatus != "ACTIVE")
        {
            return Suspended.ToProblem();
        }

        tenantContext.Set(tenantId, memberId, role);
        return await next(context);
    }

    internal sealed record TenantAccess(string TenantStatus, Guid? MemberId, string? MemberRole, string? MemberStatus);
}
