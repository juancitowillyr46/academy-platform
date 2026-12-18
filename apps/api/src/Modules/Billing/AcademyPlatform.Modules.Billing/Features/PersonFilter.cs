using AcademyPlatform.Modules.People.Contracts;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;

namespace AcademyPlatform.Modules.Billing.Features;

/// <summary>The player or the guardian a list of charges or payments is filtered by: at most one, and of the academy.</summary>
internal static class PersonFilter
{
    private static readonly Error OnlyOne =
        new("VALIDATION_ERROR", "Datos inválidos", "Filtra por jugador o por acudiente, no por los dos.", StatusCodes.Status400BadRequest, "guardianId");
    private static readonly Error PlayerNotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El jugador no existe.", StatusCodes.Status404NotFound);
    private static readonly Error GuardianNotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El acudiente no existe.", StatusCodes.Status404NotFound);

    public static async Task<Error?> CheckAsync(IPlayerDirectory people, Guid? playerId, Guid? guardianId, CancellationToken ct)
    {
        if (playerId is not null && guardianId is not null)
        {
            return OnlyOne;
        }

        if (playerId is { } player && await people.FindAsync(player, ct) is null)
        {
            return PlayerNotFound;
        }

        return guardianId is { } guardian && await people.PlayersOfGuardianAsync(guardian, ct) is null ? GuardianNotFound : null;
    }
}
