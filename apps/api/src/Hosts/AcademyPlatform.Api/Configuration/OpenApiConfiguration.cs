using Scalar.AspNetCore;

namespace AcademyPlatform.Api.Configuration;

/// <summary>OpenAPI v1 document generated from code, and Scalar (Development only).</summary>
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

    /// <summary>Maps <c>/openapi/v1.json</c> and <c>/scalar</c> in Development only; elsewhere they do not exist (404).</summary>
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
