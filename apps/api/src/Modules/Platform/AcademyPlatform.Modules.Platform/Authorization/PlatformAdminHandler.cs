using AcademyPlatform.Modules.Platform.Persistence;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Platform.Authorization;

internal sealed class PlatformAdminRequirement : IAuthorizationRequirement;

/// <summary>Comprueba que el usuario del token sea administrador de plataforma. La base lo repite al escribir.</summary>
internal sealed class PlatformAdminHandler(AppDbContext db, ICurrentUser currentUser) : AuthorizationHandler<PlatformAdminRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PlatformAdminRequirement requirement)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (currentUser.UserId is { } userId && await db.Set<PlatformAdmin>().AnyAsync(a => a.UserId == userId))
        {
            context.Succeed(requirement);
        }
    }
}
