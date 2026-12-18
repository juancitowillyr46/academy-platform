using System.Text.RegularExpressions;

namespace AcademyPlatform.Architecture.Tests;

/// <summary>Dependency rules between projects (design.md D2). Returns one message per forbidden reference.</summary>
internal static partial class DependencyRules
{
    private const string Prefix = "AcademyPlatform.";
    private const string Kernel = Prefix + "Shared.Kernel";
    private const string SharedContracts = Prefix + "Shared.Contracts";
    private const string SharedInfrastructure = Prefix + "Shared.Infrastructure";
    private const string Supabase = Prefix + "Providers.Supabase";
    private const string Email = Prefix + "Providers.Email";
    private const string Pdf = Prefix + "Providers.Pdf";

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
                    violations.Add($"{source} cannot reference {target}: {reason}");
                }
            }
        }

        return violations;
    }

    private static string? Check(string source, string target)
    {
        if (source.StartsWith(Prefix + "Architecture.Tests", StringComparison.Ordinal))
        {
            return "architecture tests do not reference projects (they read the .csproj files)";
        }

        if (source is Prefix + "Api" or Prefix + "UnitTests" or Prefix + "Integration.Tests" or Prefix + "E2E.Tests")
        {
            return null; // the host and the test projects see everything
        }

        if (source == Kernel)
        {
            return "Shared.Kernel references no project";
        }

        if (target is Supabase or Email or Pdf)
        {
            return "only the host may reference Providers.*";
        }

        if (source == SharedContracts)
        {
            return target == Kernel ? null : "Shared.Contracts may only reference Shared.Kernel";
        }

        if (source is SharedInfrastructure or Supabase or Email or Pdf)
        {
            return target is Kernel or SharedContracts ? null : "may only reference Shared.Kernel and Shared.Contracts";
        }

        Match from = ModuleName().Match(source);
        if (!from.Success)
        {
            return "unknown project: add it to the dependency rules";
        }

        if (from.Groups["contracts"].Success)
        {
            return target is Kernel or SharedContracts ? null : "a *.Contracts may only reference Shared.Kernel and Shared.Contracts";
        }

        if (target is Kernel or SharedContracts or SharedInfrastructure)
        {
            return null;
        }

        Match to = ModuleName().Match(target);
        if (to.Success && to.Groups["contracts"].Success)
        {
            return null; // any module's *.Contracts (its own included)
        }

        return "a module may only reference another module's *.Contracts, never its core";
    }
}
