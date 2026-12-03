using System.Data.Common;
using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Tenancy.Features.ChangeMemberStatus;

public sealed class ChangeMemberStatusHandler(AppDbContext db)
{
    private const string LastOwnerState = "AP001"; // raised by the trigger guard_tenant_member

    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El recurso solicitado no existe.", StatusCodes.Status404NotFound);
    private static readonly Error LastOwner = new("LAST_OWNER", "Último owner", "La academia debe tener al menos un owner activo.", StatusCodes.Status409Conflict);

    public async Task<Result<ChangeMemberStatusResponse>> Handle(Guid memberId, ChangeMemberStatusRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        TenantMember? member = await db.Set<TenantMember>().SingleOrDefaultAsync(m => m.Id == memberId, ct);
        if (member is null)
        {
            return NotFound;
        }

        member.Status = request.Status!.Value; // the validator requires it
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is DbException { SqlState: LastOwnerState })
        {
            return LastOwner;
        }

        return new ChangeMemberStatusResponse(member.Id, member.Status);
    }
}
