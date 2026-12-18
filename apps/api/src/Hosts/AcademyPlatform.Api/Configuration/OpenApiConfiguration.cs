using Microsoft.OpenApi;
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
            options.AddDocumentTransformer((document, _, _) => RemoveProblemDetailsReplacedByApiProblem(document));
        });
        return services;
    }

    private static Task RemoveProblemDetailsReplacedByApiProblem(OpenApiDocument document)
    {
        document.Components?.Schemas?.Remove("ProblemDetails");
        return Task.CompletedTask;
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
