using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Kernel.Results;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Integration.Tests.Conventions;

public enum SampleState
{
    Active,
    PastDue,
}

public sealed record CreateSampleRequest(string? Name, int Quantity);

public sealed class CreateSampleValidator : AbstractValidator<CreateSampleRequest>
{
    public CreateSampleValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Quantity).GreaterThan(0);
    }
}

public sealed record SampleResponse(Guid Id, string DisplayName, SampleState State, SampleState? OptionalState, DateOnly StartDate, DateTimeOffset CreatedAt);

/// <summary>Aplicación mínima con las convenciones registradas igual que el host, más endpoints de prueba.</summary>
internal static class ConventionsTestApp
{
    public static async Task<WebApplication> StartAsync()
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Development" });
        builder.WebHost.UseTestServer();
        builder.Services.AddApiConventions();
        builder.Services.AddScoped<IValidator<CreateSampleRequest>, CreateSampleValidator>();

        WebApplication app = builder.Build();
        app.UseApiConventions();

        app.MapPost("/samples", (CreateSampleRequest request) => Results.Ok(request)).WithValidation<CreateSampleRequest>();
        app.MapGet("/boom", IResult () => throw new InvalidOperationException("SELECT * FROM secret_table; at Internal.Service.Run()"));
        app.MapGet("/business-error", () =>
            new Error("VENUE_NAME_TAKEN", "Nombre en uso", "Ya existe un lugar con ese nombre.", StatusCodes.Status409Conflict).ToProblem());
        app.MapGet("/json", () => Results.Ok(new SampleResponse(
            Guid.Parse("0190a1b2-c3d4-7e5f-8a9b-0c1d2e3f4a5b"),
            "Cancha norte",
            SampleState.PastDue,
            null,
            new DateOnly(2026, 12, 5),
            new DateTimeOffset(2026, 12, 4, 0, 10, 0, TimeSpan.Zero))));

        await app.StartAsync();
        return app;
    }
}
