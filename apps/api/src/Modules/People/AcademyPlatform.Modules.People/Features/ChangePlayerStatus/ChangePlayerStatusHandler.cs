using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.ChangePlayerStatus;

public sealed class ChangePlayerStatusHandler(AppDbContext db)
{
    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El jugador no existe.", StatusCodes.Status404NotFound);

    // Any change is allowed. The same status changes nothing: EF writes nothing and the audit log gets no row.
    public async Task<Result<ChangePlayerStatusResponse>> Handle(Guid playerId, ChangePlayerStatusRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        Player? player = await db.Set<Player>().SingleOrDefaultAsync(p => p.PersonId == playerId, ct);
        if (player is null)
        {
            return NotFound;
        }

        player.Status = request.Status!.Value; // the validator requires it
        await db.SaveChangesAsync(ct);
        return new ChangePlayerStatusResponse(player.PersonId, player.Status);
    }
}
