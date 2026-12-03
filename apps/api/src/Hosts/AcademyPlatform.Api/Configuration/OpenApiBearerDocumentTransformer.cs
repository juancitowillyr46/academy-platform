using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace AcademyPlatform.Api.Configuration;

/// <summary>Declares the Bearer (JWT) scheme in the document. Every protected operation references it.</summary>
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
