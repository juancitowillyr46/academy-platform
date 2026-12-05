using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace AcademyPlatform.Api.Configuration;

/// <summary>Error body (Problem Details, RFC 9457) as documented by the contract.</summary>
/// <param name="Type">Error type URI.</param>
/// <param name="Title">Short title.</param>
/// <param name="Status">HTTP status code.</param>
/// <param name="Detail">Detail, in Spanish.</param>
/// <param name="Instance">Request path.</param>
/// <param name="Code">Error code in UPPER_SNAKE.</param>
/// <param name="TraceId">Trace identifier.</param>
/// <param name="Errors">Validation errors by field (camelCase path), only with VALIDATION_ERROR.</param>
public sealed record ApiProblem(
    string Type,
    string Title,
    int Status,
    string Detail,
    string? Instance,
    string Code,
    string TraceId,
    IReadOnlyDictionary<string, string[]>? Errors = null);

/// <summary>Applies Bearer to protected endpoints and documents errors as Problem Details.</summary>
internal sealed class OpenApiOperationTransformer : IOpenApiOperationTransformer
{
    public const string ProblemSchemaName = "ApiProblem";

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
        IOpenApiSchema schema = await ProblemSchemaAsync(context, cancellationToken);

        if (isProtected)
        {
            AddProblem(operation, "401", "No autenticado (UNAUTHENTICATED).", schema);
        }

        if (context.Description.ParameterDescriptions.Any(p => p.Name == "tenantId"))
        {
            AddProblem(operation, "404", "Recurso inexistente o de otra academia (RESOURCE_NOT_FOUND).", schema);
        }

        AddProblem(operation, "500", "Error interno (INTERNAL_ERROR).", schema);

        // Endpoints declare their errors with .ProducesProblem(), whose framework schema has no code,
        // traceId or errors: every Problem Details response documents the body the API really sends.
        foreach (IOpenApiResponse response in operation.Responses.Values)
        {
            if (response.Content?.TryGetValue("application/problem+json", out OpenApiMediaType? media) == true)
            {
                media.Schema = schema;
            }
        }
    }

    /// <summary>One shared component, referenced by every error response.</summary>
    private static async Task<IOpenApiSchema> ProblemSchemaAsync(OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        OpenApiDocument document = context.Document!;
        document.Components ??= new OpenApiComponents();
        document.Components.Schemas ??= new Dictionary<string, IOpenApiSchema>();
        if (!document.Components.Schemas.ContainsKey(ProblemSchemaName))
        {
            document.Components.Schemas[ProblemSchemaName] =
                await context.GetOrCreateSchemaAsync(typeof(ApiProblem), cancellationToken: cancellationToken);
        }

        return new OpenApiSchemaReference(ProblemSchemaName, document);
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
