using System.Security.Claims;
using AcademyPlatform.Shared.Contracts;
using Microsoft.AspNetCore.Http;

namespace AcademyPlatform.Providers.Supabase;

/// <summary>Reads the <c>sub</c> claim of the Supabase JWT (<c>MapInboundClaims = false</c>: the claim keeps its name).</summary>
internal sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid? UserId =>
        Guid.TryParse(accessor.HttpContext?.User.FindFirstValue("sub"), out Guid id) ? id : null;
}
