using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;

namespace AcademyPlatform.Modules.Billing.Features;

internal static class ConceptErrors
{
    public static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El concepto no existe.", StatusCodes.Status404NotFound);
    public static readonly Error InUse = new("CONCEPT_IN_USE", "Concepto en uso", "El concepto está en un paquete o ya se cobró. Puedes desactivarlo.", StatusCodes.Status409Conflict);
}
