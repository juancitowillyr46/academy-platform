using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;

namespace AcademyPlatform.Modules.Billing.Features;

internal static class PaymentErrors
{
    public static readonly Error PaymentNotFound = NotFound("El pago no existe.");
    public static readonly Error PayerNotFound = NotFound("El acudiente no existe.");
    public static readonly Error ChargeNotFound = NotFound("El cobro no existe.");
    public static readonly Error PayerNotLinked =
        new("PAYER_NOT_LINKED", "Acudiente no vinculado", "El acudiente no está vinculado al jugador de algún cobro.", StatusCodes.Status409Conflict);
    public static readonly Error ChargeAlreadyPaid =
        new("CHARGE_ALREADY_PAID", "Cobro ya pagado", "Algún cobro ya está pagado o anulado.", StatusCodes.Status409Conflict);
    public static readonly Error AllocationExceedsBalance =
        new("ALLOCATION_EXCEEDS_BALANCE", "Abono mayor al saldo", "Algún abono es mayor a lo que falta por pagar de su cobro.", StatusCodes.Status409Conflict);
    public static readonly Error IdempotencyKeyReused =
        new("IDEMPOTENCY_KEY_REUSED", "Llave ya usada", "Esta llave ya se usó con otro pago.", StatusCodes.Status409Conflict);
    public static readonly Error PaymentAlreadyReversed =
        new("PAYMENT_ALREADY_REVERSED", "Pago ya revertido", "Este pago ya fue revertido.", StatusCodes.Status409Conflict);
    public static readonly Error FuturePaidOn =
        new("VALIDATION_ERROR", "Datos inválidos", "La fecha del pago no puede ser posterior a hoy.", StatusCodes.Status400BadRequest, "paidOn");

    private static Error NotFound(string detail) => new("RESOURCE_NOT_FOUND", "No encontrado", detail, StatusCodes.Status404NotFound);
}
