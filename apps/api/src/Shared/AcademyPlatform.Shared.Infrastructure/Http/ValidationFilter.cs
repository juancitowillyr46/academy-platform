using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Shared.Infrastructure.Http;

public static class ValidationFilter
{
    /// <summary>Ejecuta el <see cref="IValidator{T}"/> del slice antes del handler y responde 400 <c>VALIDATION_ERROR</c> con <c>errors</c> por campo.</summary>
    public static RouteHandlerBuilder WithValidation<TRequest>(this RouteHandlerBuilder builder)
        where TRequest : class
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.AddEndpointFilter(async (context, next) =>
        {
            TRequest? request = context.Arguments.OfType<TRequest>().FirstOrDefault();
            if (request is null)
            {
                return ValidationProblem(new Dictionary<string, string[]> { ["body"] = ["El cuerpo de la petición es obligatorio."] });
            }

            var validator = context.HttpContext.RequestServices.GetRequiredService<IValidator<TRequest>>();
            var validation = await validator.ValidateAsync(request, context.HttpContext.RequestAborted);
            if (validation.IsValid)
            {
                return await next(context);
            }

            var errors = validation.Errors
                .GroupBy(failure => ToCamelPath(failure.PropertyName), StringComparer.Ordinal)
                .ToDictionary(group => group.Key, group => group.Select(f => f.ErrorMessage).ToArray(), StringComparer.Ordinal);
            return ValidationProblem(errors);
        });
    }

    internal static IResult ValidationProblem(IReadOnlyDictionary<string, string[]> errors) =>
        new ProblemResult(StatusCodes.Status400BadRequest, "VALIDATION_ERROR", "Datos inválidos", "Uno o más campos no son válidos.", errors);

    private static string ToCamelPath(string path) =>
        string.Join('.', path.Split('.').Select(segment => segment.Length == 0 ? segment : char.ToLowerInvariant(segment[0]) + segment[1..]));
}
