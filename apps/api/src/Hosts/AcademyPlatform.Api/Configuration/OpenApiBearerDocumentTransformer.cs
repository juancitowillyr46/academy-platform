using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace AcademyPlatform.Api.Configuration;

/// <summary>Declara el esquema Bearer (JWT) en el documento. Cada operación protegida lo referencia.</summary>
internal sealed class OpenApiBearerDocumentTransformer : IOpenApiDocumentTransformer
{
    public const string SchemeName = "Bearer";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[SchemeName] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Token de acceso de Supabase Auth.",
        };
        return Task.CompletedTask;
    }
}
