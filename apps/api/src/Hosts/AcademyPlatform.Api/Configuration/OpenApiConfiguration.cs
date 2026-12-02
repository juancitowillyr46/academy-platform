using Scalar.AspNetCore;

namespace AcademyPlatform.Api.Configuration;

/// <summary>Documento OpenAPI v1 generado desde el código y Scalar (solo Development).</summary>
public static class OpenApiConfiguration
{
    public const string DocumentName = "v1";

    public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddOpenApi(DocumentName, options =>
        {
            options.AddDocumentTransformer<OpenApiBearerDocumentTransformer>();
            options.AddOperationTransformer<OpenApiOperationTransformer>();
        });
        return services;
    }

    /// <summary>Mapea <c>/openapi/v1.json</c> y <c>/scalar</c> solo en Development; en otro entorno no existen (404).</summary>
    public static IEndpointRouteBuilder MapApiDocumentation(this IEndpointRouteBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        if (!app.ServiceProvider.GetRequiredService<IHostEnvironment>().IsDevelopment())
        {
            return app;
        }

        app.MapOpenApi();
        app.MapScalarApiReference(options => options.AddPreferredSecuritySchemes(OpenApiBearerDocumentTransformer.SchemeName));
        return app;
    }
}
