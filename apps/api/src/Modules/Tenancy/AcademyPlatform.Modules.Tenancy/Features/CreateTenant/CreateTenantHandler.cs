using System.Diagnostics;
using System.Security.Cryptography;
using AcademyPlatform.Modules.Tenancy.Domain;
using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AcademyPlatform.Modules.Tenancy.Features.CreateTenant;

/// <summary>Da de alta la academia con la función <c>create_platform_tenant</c>: el administrador no es miembro y RLS le impide escribirla con EF.</summary>
public sealed class CreateTenantHandler(AppDbContext db, IOptions<SlugOptions> slugs)
{
    private const int MaxAttempts = 50;

    private static readonly Error SlugTaken = new("SLUG_TAKEN", "Slug en uso", "Ya existe una academia con ese slug.", StatusCodes.Status409Conflict);
    private static readonly Error NotAdmin = new("INSUFFICIENT_ROLE", "Permiso insuficiente", "No tienes permiso para esta acción.", StatusCodes.Status403Forbidden);

    public async Task<Result<CreateTenantResponse>> Handle(CreateTenantRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        BusinessType businessType = request.BusinessType!.Value; // el validador exige que venga
        var id = Guid.CreateVersion7();
        var ownerId = Guid.CreateVersion7();

        // El token se descarta: HU-01.03 emite otro al enviar la invitación.
        string tokenHash = Convert.ToHexStringLower(SHA256.HashData(RandomNumberGenerator.GetBytes(32)));
        string businessCode = UpperSnake.ToCode(businessType.ToString());
        string? requestId = Activity.Current?.Id;

        IEnumerable<string> candidates = request.Slug is { } sent ? [sent] : SlugGenerator.Candidates(request.Name, slugs.Value.Reserved).Take(MaxAttempts);
        foreach (string slug in candidates)
        {
            string result = (await db.Database
                .SqlQuery<string>($"""
                    select public.create_platform_tenant({id}, {ownerId}, {request.Name}, {slug}, {businessCode}, {request.OwnerEmail}, {tokenHash}, {requestId}) as "Value"
                    """)
                .ToListAsync(ct))[0];
            switch (result)
            {
                case "SLUG_TAKEN":
                    continue;
                case "NOT_PLATFORM_ADMIN":
                    return NotAdmin;
                default:
                    bool member = result == "MEMBER_CREATED";
                    return new CreateTenantResponse(id, request.Name, slug, businessType, TenantStatus.Active, member ? ownerId : null, member ? null : ownerId);
            }
        }

        return SlugTaken;
    }
}
