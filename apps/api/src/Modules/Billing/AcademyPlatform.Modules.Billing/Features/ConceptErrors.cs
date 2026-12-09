using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;

namespace AcademyPlatform.Modules.Billing.Features;

internal static class ConceptErrors
{
    public static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El concepto no existe.", StatusCodes.Status404NotFound);
}
