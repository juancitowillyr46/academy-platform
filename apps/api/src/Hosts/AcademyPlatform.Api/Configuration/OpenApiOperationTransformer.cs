using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace AcademyPlatform.Api.Configuration;

/// <summary>Cuerpo de error (Problem Details, RFC 9457) tal como lo documenta el contrato.</summary>
/// <param name="Type">URI del tipo de error.</param>
/// <param name="Title">Título corto.</param>
/// <param name="Status">Código HTTP.</param>
/// <param name="Detail">Detalle en español.</param>
/// <param name="Instance">Ruta de la petición.</param>
/// <param name="Code">Código de error en UPPER_SNAKE.</param>
/// <param name="TraceId">Identificador de traza.</param>
public sealed record ApiProblem(string Type, string Title, int Status, string Detail, string? Instance, string Code, string TraceId);

/// <summary>Aplica Bearer a los endpoints protegidos y documenta los errores como Problem Details.</summary>
internal sealed class OpenApiOperationTransformer : IOpenApiOperationTransformer
{
    public async Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        bool isProtected = context.Description.ActionDescriptor.EndpointMetadata.OfType<IAuthorizeData>().Any()
            && !context.Description.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any();

        if (isProtected)
        {
            operation.Security ??= [];
            operation.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(OpenApiBearerDocumentTransformer.SchemeName, context.Document)] = [],
            });
        }

        operation.Responses ??= [];
        IOpenApiSchema schema = await context.GetOrCreateSchemaAsync(typeof(ApiProblem), cancellationToken: cancellationToken);

        if (isProtected)
        {
            AddProblem(operation, "401", "No autenticado (UNAUTHENTICATED).", schema);
        }

        if (context.Description.ParameterDescriptions.Any(p => p.Name == "tenantId"))
        {
            AddProblem(operation, "404", "Recurso inexistente o de otra academia (RESOURCE_NOT_FOUND).", schema);
        }

        AddProblem(operation, "500", "Error interno (INTERNAL_ERROR).", schema);
    }

    private static void AddProblem(OpenApiOperation operation, string status, string description, IOpenApiSchema schema)
    {
        operation.Responses![status] = new OpenApiResponse
        {
            Description = description,
            Content = new Dictionary<string, OpenApiMediaType>
            {
                ["application/problem+json"] = new OpenApiMediaType { Schema = schema },
            },
        };
    }
}
