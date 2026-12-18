using Scalar.AspNetCore;

namespace AcademyPlatform.Api.Configuration;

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

            // Every error response now points to ApiProblem; the framework ProblemDetails (no code) is left unused.
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Components?.Schemas?.Remove("ProblemDetails");
                return Task.CompletedTask;
            });
        });
        return services;
    }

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
