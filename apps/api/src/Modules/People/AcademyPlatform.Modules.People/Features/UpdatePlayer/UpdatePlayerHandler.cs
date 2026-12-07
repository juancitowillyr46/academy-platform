using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AcademyPlatform.Modules.People.Features.UpdatePlayer;

public sealed class UpdatePlayerHandler(AppDbContext db)
{
    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El jugador no existe.", StatusCodes.Status404NotFound);
    private static readonly Error JoinedBeforeBirth = new("VALIDATION_ERROR", "Datos inválidos", "La fecha de ingreso no puede ser anterior a la fecha de nacimiento.", StatusCodes.Status400BadRequest, "joinedAt");

    // Any status is allowed. The same values change nothing: EF writes nothing and the audit log gets no row.
    public async Task<Result<UpdatePlayerResponse>> Handle(Guid playerId, UpdatePlayerRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync(ct);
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
        player.DominantFoot = request.DominantFoot ?? player.DominantFoot;
        player.LeagueCardNumber = request.LeagueCardNumber?.ToUpperInvariant() ?? player.LeagueCardNumber;
        if (request.OtherPositions is { } others)
        {
            await ReplacePositionsAsync(player, request.PrimaryPosition, others, ct);
        }

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return new UpdatePlayerResponse(player.PersonId, player.Status);
    }

    // The positions sent replace the saved ones (HU-02.05). The old ones are deleted first, in their own SaveChanges,
    // so the one-primary index never sees two primaries and EF never tracks the same key twice; the transaction keeps it all or nothing.
    private async Task ReplacePositionsAsync(Player player, Position? primary, IReadOnlyList<Position> others, CancellationToken ct)
    {
        List<PlayerPosition> saved = await db.Set<PlayerPosition>().Where(p => p.PlayerId == player.PersonId).ToListAsync(ct);
        var wanted = others.Select(p => (Position: p, IsPrimary: false)).ToList();
        if (primary is { } main)
        {
            wanted.Add((main, true));
        }

        if (saved.Count == wanted.Count && saved.All(s => wanted.Contains((s.Position, s.IsPrimary))))
        {
            return;
        }

        db.RemoveRange(saved);
        await db.SaveChangesAsync(ct);
        db.AddRange(wanted.Select(w => new PlayerPosition { PlayerId = player.PersonId, Position = w.Position, IsPrimary = w.IsPrimary }));
    }
}
