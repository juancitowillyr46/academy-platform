using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;

namespace AcademyPlatform.Modules.Billing.Features;

internal static class EnrollmentErrors
{
    public static readonly Error PlayerNotFound = NotFound("El jugador no existe.");
    public static readonly Error EnrollmentNotFound = NotFound("La inscripción no existe.");
    public static readonly Error PackageNotFound = NotFound("El paquete no existe.");
    public static readonly Error PlayerNotActive =
        new("PLAYER_NOT_ACTIVE", "Jugador no activo", "Solo se inscribe o se cobra a un jugador activo.", StatusCodes.Status409Conflict);
    public static readonly Error AlreadyEnrolled =
        new("PLAYER_ALREADY_ENROLLED", "Jugador ya inscrito", "El jugador ya tiene una inscripción.", StatusCodes.Status409Conflict);
    public static readonly Error PackageNotAvailable =
        new("PACKAGE_NOT_AVAILABLE", "Paquete no disponible", "El paquete ya no se puede usar.", StatusCodes.Status409Conflict);
    public static readonly Error HasCharges =
        new("ENROLLMENT_HAS_CHARGES", "Ya tiene cobros", "La inscripción ya tiene cobros asignados.", StatusCodes.Status409Conflict);
    public static readonly Error WithoutCharges =
        new("ENROLLMENT_WITHOUT_CHARGES", "Sin cobros", "La inscripción no tiene cobros.", StatusCodes.Status409Conflict);
    public static readonly Error ChargeHasPayments =
        new("CHARGE_HAS_PAYMENTS", "Cobro con pagos", "Hay cobros con pagos: no se pueden quitar.", StatusCodes.Status409Conflict);

    public static Error Invalid(string field, string detail) => new("VALIDATION_ERROR", "Datos inválidos", detail, StatusCodes.Status400BadRequest, field);

    private static Error NotFound(string detail) => new("RESOURCE_NOT_FOUND", "No encontrado", detail, StatusCodes.Status404NotFound);
}
