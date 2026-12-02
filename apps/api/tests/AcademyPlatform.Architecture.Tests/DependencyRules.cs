using System.Text.RegularExpressions;

namespace AcademyPlatform.Architecture.Tests;

/// <summary>Reglas de dependencia entre proyectos (design.md D2). Devuelve un mensaje por cada referencia prohibida.</summary>
internal static partial class DependencyRules
{
    private const string Prefix = "AcademyPlatform.";
    private const string Kernel = Prefix + "Shared.Kernel";
    private const string SharedContracts = Prefix + "Shared.Contracts";
    private const string SharedInfrastructure = Prefix + "Shared.Infrastructure";
    private const string Supabase = Prefix + "Providers.Supabase";

    [GeneratedRegex(@"^AcademyPlatform\.Modules\.(?<module>[A-Za-z]+)(?<contracts>\.Contracts)?$")]
    private static partial Regex ModuleName();

    public static IReadOnlyList<string> Validate(IReadOnlyDictionary<string, IReadOnlySet<string>> graph)
    {
        var violations = new List<string>();
        foreach ((string source, IReadOnlySet<string> targets) in graph)
        {
            foreach (string target in targets.Order(StringComparer.Ordinal))
            {
                string? reason = Check(source, target);
                if (reason is not null)
                {
                    violations.Add($"{source} no puede referenciar {target}: {reason}");
                }
            }
        }

        return violations;
    }

    private static string? Check(string source, string target)
    {
        if (source.StartsWith(Prefix + "Architecture.Tests", StringComparison.Ordinal))
        {
            return "las pruebas de arquitectura no referencian proyectos (leen los .csproj)";
        }

        if (source is Prefix + "Api" or Prefix + "UnitTests" or Prefix + "Integration.Tests" or Prefix + "E2E.Tests")
        {
            return null; // el host y los proyectos de prueba ven todo
        }

        if (source == Kernel)
        {
            return "Shared.Kernel no referencia a ningún proyecto";
        }

        if (target == Supabase)
        {
            return "solo el host puede referenciar Providers.Supabase";
        }

        if (source == SharedContracts)
        {
            return target == Kernel ? null : "Shared.Contracts solo puede referenciar Shared.Kernel";
        }

        if (source is SharedInfrastructure or Supabase)
        {
            return target is Kernel or SharedContracts ? null : "solo puede referenciar Shared.Kernel y Shared.Contracts";
        }

        Match from = ModuleName().Match(source);
        if (!from.Success)
        {
            return "proyecto desconocido: agrégalo a las reglas de dependencia";
        }

        if (from.Groups["contracts"].Success)
        {
            return target is Kernel or SharedContracts ? null : "un *.Contracts solo puede referenciar Shared.Kernel y Shared.Contracts";
        }

        if (target is Kernel or SharedContracts or SharedInfrastructure)
        {
            return null;
        }

        Match to = ModuleName().Match(target);
        if (to.Success && to.Groups["contracts"].Success)
        {
            return null; // el *.Contracts de cualquier módulo (incluido el propio)
        }

        return "un módulo solo puede referenciar el *.Contracts de otro módulo, nunca su núcleo";
    }
}
