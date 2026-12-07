using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.UpdatePlayer;

public sealed class UpdatePlayerHandler(AppDbContext db)
{
    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El jugador no existe.", StatusCodes.Status404NotFound);
    private static readonly Error JoinedBeforeBirth = new("VALIDATION_ERROR", "Datos inválidos", "La fecha de ingreso no puede ser anterior a la fecha de nacimiento.", StatusCodes.Status400BadRequest, "joinedAt");

    // Any status is allowed. The same values change nothing: EF writes nothing and the audit log gets no row.
    public async Task<Result<UpdatePlayerResponse>> Handle(Guid playerId, UpdatePlayerRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        Player? player = await db.Set<Player>().SingleOrDefaultAsync(p => p.PersonId == playerId, ct);
        if (player is null)
        {
            return NotFound;
        }

        if (request.JoinedAt is { } joinedAt)
        {
            DateOnly? birthDate = await db.Set<Person>().Where(p => p.Id == playerId).Select(p => p.BirthDate).SingleAsync(ct);
            if (joinedAt < birthDate)
            {
                return JoinedBeforeBirth;
            }

            player.JoinedAt = joinedAt;
        }

        player.Status = request.Status ?? player.Status;
        await db.SaveChangesAsync(ct);
        return new UpdatePlayerResponse(player.PersonId, player.Status);
    }
}
