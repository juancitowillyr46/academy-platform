using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;

namespace AcademyPlatform.Modules.Billing.Features.RegisterPayment;

/// <summary>The <c>Idempotency-Key</c> header that makes a retried payment register once (6.2).</summary>
public static class IdempotencyKey
{
    public const string Header = "Idempotency-Key";
    private const int MaxLength = 100;

    public static Error? Check(string? key) =>
        string.IsNullOrWhiteSpace(key) || key.Length > MaxLength
            ? new Error("VALIDATION_ERROR", "Datos inválidos", $"El encabezado {Header} es obligatorio, de 1 a {MaxLength} caracteres.", StatusCodes.Status400BadRequest, "idempotencyKey")
            : null;
}
