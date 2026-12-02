using Xunit;

namespace AcademyPlatform.Architecture.Tests;

public class DependencyRulesTests
{
    private const string Prefix = "AcademyPlatform.";

    private static Dictionary<string, IReadOnlySet<string>> Graph(params (string Source, string[] Targets)[] edges) =>
        edges.ToDictionary(e => e.Source, e => (IReadOnlySet<string>)e.Targets.ToHashSet(StringComparer.Ordinal), StringComparer.Ordinal);

    [Fact]
    public void Solution_respects_all_dependency_rules()
    {
        var violations = DependencyRules.Validate(ProjectGraph.Load());

        Assert.True(violations.Count == 0, "Dependencias prohibidas:" + Environment.NewLine + string.Join(Environment.NewLine, violations));
    }

    [Fact]
    public void Module_referencing_another_module_core_is_reported()
    {
        var graph = Graph((Prefix + "Modules.Billing", [Prefix + "Modules.People"]));

        var violations = DependencyRules.Validate(graph);

        Assert.Single(violations, v => v.Contains("AcademyPlatform.Modules.Billing no puede referenciar AcademyPlatform.Modules.People", StringComparison.Ordinal));
    }

    [Fact]
    public void Module_referencing_another_module_contracts_is_allowed()
    {
        var graph = Graph((Prefix + "Modules.Billing", [Prefix + "Modules.People.Contracts", Prefix + "Shared.Infrastructure"]));

        Assert.Empty(DependencyRules.Validate(graph));
    }

    [Fact]
    public void Module_referencing_Providers_Supabase_is_reported()
    {
        var graph = Graph((Prefix + "Modules.Tenancy", [Prefix + "Providers.Supabase"]));

        var violations = DependencyRules.Validate(graph);

        Assert.Single(violations, v => v.Contains("AcademyPlatform.Providers.Supabase", StringComparison.Ordinal));
    }

    [Fact]
    public void Shared_Kernel_referencing_any_project_is_reported()
    {
        var graph = Graph((Prefix + "Shared.Kernel", [Prefix + "Shared.Contracts"]));

        var violations = DependencyRules.Validate(graph);

        Assert.Single(violations, v => v.Contains("AcademyPlatform.Shared.Kernel no puede referenciar AcademyPlatform.Shared.Contracts", StringComparison.Ordinal));
    }

    [Fact]
    public void Contracts_referencing_another_Contracts_is_reported()
    {
        var graph = Graph((Prefix + "Modules.Tenancy.Contracts", [Prefix + "Modules.Platform.Contracts"]));

        Assert.Single(DependencyRules.Validate(graph));
    }

    [Fact]
    public void Non_host_project_outside_the_allowed_set_is_reported()
    {
        var graph = Graph((Prefix + "Shared.Infrastructure", [Prefix + "Modules.Tenancy"]));

        Assert.Single(DependencyRules.Validate(graph));
    }

    [Fact]
    public void Host_may_reference_everything()
    {
        var graph = Graph((Prefix + "Api", [Prefix + "Modules.Tenancy", Prefix + "Providers.Supabase", Prefix + "Shared.Kernel"]));

        Assert.Empty(DependencyRules.Validate(graph));
    }
}
