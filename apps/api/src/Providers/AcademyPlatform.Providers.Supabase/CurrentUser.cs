using System.Security.Claims;
using AcademyPlatform.Shared.Contracts;
using Microsoft.AspNetCore.Http;

namespace AcademyPlatform.Providers.Supabase;

/// <summary>Lee el claim <c>sub</c> del JWT de Supabase (<c>MapInboundClaims = false</c>: el claim conserva su nombre).</summary>
internal sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid? UserId =>
        Guid.TryParse(accessor.HttpContext?.User.FindFirstValue("sub"), out Guid id) ? id : null;
}
