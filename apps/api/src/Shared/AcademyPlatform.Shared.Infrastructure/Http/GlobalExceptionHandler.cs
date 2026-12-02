using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace AcademyPlatform.Shared.Infrastructure.Http;

/// <summary>Convierte toda excepción en Problem Details sin exponer stack trace, SQL ni nombres internos; el detalle queda en el log.</summary>
internal sealed partial class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ProblemResult result;
        if (exception is BadHttpRequestException)
        {
            result = new ProblemResult(StatusCodes.Status400BadRequest, "VALIDATION_ERROR", "Petición inválida", "La petición no tiene un formato válido.");
        }
        else
        {
            LogUnhandled(logger, exception);
            result = new ProblemResult(StatusCodes.Status500InternalServerError, "INTERNAL_ERROR", "Error interno", "Ocurrió un error inesperado. Intenta de nuevo más tarde.");
        }

        await result.ExecuteAsync(httpContext);
        return true;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Excepción no controlada")]
    private static partial void LogUnhandled(ILogger logger, Exception exception);
}
