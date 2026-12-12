using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;

namespace AcademyPlatform.Modules.Billing.Features;

internal static class PackageErrors
{
    public static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El paquete no existe.", StatusCodes.Status404NotFound);
}
