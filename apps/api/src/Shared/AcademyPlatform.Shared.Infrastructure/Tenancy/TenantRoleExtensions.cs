using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Shared.Infrastructure.Tenancy;

public static class TenantRoleExtensions
{
    private static readonly Error InsufficientRole = new("INSUFFICIENT_ROLE", "Permiso insuficiente", "No tienes permiso para esta acción.", StatusCodes.Status403Forbidden);

    /// <summary>For endpoints of <c>MapTenantGroup</c>: runs after B3; call it before <c>WithValidation</c>. Without an academy it denies. RLS repeats the check.</summary>
    public static RouteHandlerBuilder RequireTenantRole(this RouteHandlerBuilder builder, params TenantRole[] roles)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(roles);
        HashSet<string> allowed = [.. roles.Select(r => UpperSnake.ToCode(r.ToString()))];
        return builder.AddEndpointFilter(async (context, next) =>
        {
            string? role = context.HttpContext.RequestServices.GetRequiredService<ITenantContext>().Role;
            return role is not null && allowed.Contains(role) ? await next(context) : InsufficientRole.ToProblem();
        });
    }
}
