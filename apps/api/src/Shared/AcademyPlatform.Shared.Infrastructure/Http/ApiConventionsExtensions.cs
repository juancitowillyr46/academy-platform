using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Shared.Infrastructure.Http;

public static class ApiConventionsExtensions
{
    private static readonly Dictionary<int, (string Code, string Title, string Detail)> DefaultsByStatus = new()
    {
        [StatusCodes.Status400BadRequest] = ("VALIDATION_ERROR", "Petición inválida", "La petición no es válida."),
        [StatusCodes.Status401Unauthorized] = ("UNAUTHENTICATED", "No autenticado", "Debes iniciar sesión."),
        [StatusCodes.Status403Forbidden] = ("INSUFFICIENT_ROLE", "Permiso insuficiente", "No tienes permiso para esta acción."),
        [StatusCodes.Status404NotFound] = ("RESOURCE_NOT_FOUND", "No encontrado", "El recurso solicitado no existe."),
        [StatusCodes.Status405MethodNotAllowed] = ("METHOD_NOT_ALLOWED", "Método no permitido", "El método HTTP no está permitido en esta ruta."),
        [StatusCodes.Status500InternalServerError] = ("INTERNAL_ERROR", "Error interno", "Ocurrió un error inesperado. Intenta de nuevo más tarde."),
    };

    /// <summary>Registers JSON (camelCase, UPPER_SNAKE enums), Problem Details and validation messages in Spanish.</summary>
    public static IServiceCollection AddApiConventions(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("es");

        services.ConfigureHttpJsonOptions(ConfigureJson);
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails(options => options.CustomizeProblemDetails = Customize);
        return services;
    }

    /// <summary>Turns on global error handling (exceptions and 4xx/5xx codes without a body).</summary>
    public static IApplicationBuilder UseApiConventions(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        app.UseExceptionHandler();
        app.UseStatusCodePages();
        return app;
    }

    internal static void ConfigureJson(JsonOptions options)
    {
        JsonSerializerOptions json = options.SerializerOptions;
        json.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        json.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
        json.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
        // Numbers are numbers: "5" is rejected, and the contract types integers as integer only.
        json.NumberHandling = JsonNumberHandling.Strict;
        json.Converters.Add(new UpperSnakeEnumJsonConverterFactory());
    }

    private static void Customize(ProblemDetailsContext context)
    {
        Microsoft.AspNetCore.Mvc.ProblemDetails problem = context.ProblemDetails;
        int status = problem.Status ?? context.HttpContext.Response.StatusCode;
        problem.Status = status;

        if (DefaultsByStatus.TryGetValue(status, out var defaults))
        {
            if (!problem.Extensions.ContainsKey("code"))
            {
                problem.Extensions["code"] = defaults.Code;
                problem.Title = defaults.Title;
                problem.Detail = defaults.Detail;
            }
        }
        else if (!problem.Extensions.ContainsKey("code"))
        {
            problem.Extensions["code"] = "INTERNAL_ERROR";
        }

        string code = (string)problem.Extensions["code"]!;
        problem.Type = $"https://academy-platform/errors/{code.ToLowerInvariant().Replace('_', '-')}";
        problem.Extensions["traceId"] = Activity.Current?.TraceId.ToString() ?? context.HttpContext.TraceIdentifier;
    }
}
