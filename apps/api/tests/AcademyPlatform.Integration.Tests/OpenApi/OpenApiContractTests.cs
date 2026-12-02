using System.Text.Encodings.Web;
using System.Text.Json;

namespace AcademyPlatform.Integration.Tests.OpenApi;

[Trait("Category", "Integration")]
public sealed class OpenApiContractTests
{
    private const string UpdateVariable = "UPDATE_OPENAPI";

    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    // [Int] Criterio 3 (verificación en CI): el contrato versionado coincide con el que genera el código.
    [Fact]
    public async Task Versioned_contract_matches_the_generated_document()
    {
        await using var factory = new OpenApiFactory("Development");
        using var client = factory.CreateClient();
        string generated = Normalize(await client.GetStringAsync(new Uri("/openapi/v1.json", UriKind.Relative))) + "\n";
        string path = ContractPath();

        if (Environment.GetEnvironmentVariable(UpdateVariable) == "1")
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, generated);
            return;
        }

        string versioned = File.Exists(path) ? Normalize(await File.ReadAllTextAsync(path)) + "\n" : string.Empty;
        Assert.True(
            versioned == generated,
            $"El contrato OpenAPI cambió: ejecuta `{UpdateVariable}=1 dotnet test apps/api/AcademyPlatform.slnx --filter OpenApiContract` y commitea apps/api/openapi/v1.json.");
    }

    private static string Normalize(string json) => json.ReplaceLineEndings("\n").TrimEnd();

    private static string ContractPath()
    {
        DirectoryInfo? dir = new(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "AcademyPlatform.slnx")))
        {
            dir = dir.Parent;
        }

        return Path.Combine(dir?.FullName ?? throw new InvalidOperationException("No se encontró AcademyPlatform.slnx."), "openapi", "v1.json");
    }
}
