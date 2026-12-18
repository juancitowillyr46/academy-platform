using Xunit;

namespace AcademyPlatform.Architecture.Tests;

public class SolutionStructureTests
{
    private static readonly string[] Modules = ["Tenancy", "Platform", "People", "Groups", "Billing", "Invoicing", "Notifications", "Audit"];

    [Fact]
    public void Expected_projects_exist_and_are_in_the_solution()
    {
        var expected = new List<string>
        {
            "AcademyPlatform.Api",
            "AcademyPlatform.Shared.Kernel",
            "AcademyPlatform.Shared.Contracts",
            "AcademyPlatform.Shared.Infrastructure",
            "AcademyPlatform.Providers.Supabase",
            "AcademyPlatform.Providers.Email",
            "AcademyPlatform.Providers.Pdf",
            "AcademyPlatform.UnitTests",
            "AcademyPlatform.Architecture.Tests",
            "AcademyPlatform.Integration.Tests",
            "AcademyPlatform.E2E.Tests",
        };
        foreach (string module in Modules)
        {
            expected.Add($"AcademyPlatform.Modules.{module}");
            expected.Add($"AcademyPlatform.Modules.{module}.Contracts");
        }

        var graph = ProjectGraph.Load();
        string solution = File.ReadAllText(Path.Combine(ProjectGraph.ApiRoot, "AcademyPlatform.slnx"));

        foreach (string project in expected)
        {
            Assert.True(graph.ContainsKey(project), $"Missing project {project}");
            Assert.Contains(project + ".csproj", solution, StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData("apps/api/Directory.Build.props")]
    [InlineData("apps/api/Directory.Packages.props")]
    [InlineData("apps/api/CLAUDE.md")]
    [InlineData("global.json")]
    [InlineData(".editorconfig")]
    [InlineData("README.md")]
    [InlineData("CLAUDE.md")]
    [InlineData("docs/README.md")]
    [InlineData(".github/workflows/api.yml")]
    [InlineData(".claude/agents/story-developer.md")]
    [InlineData(".claude/agents/tenant-isolation-reviewer.md")]
    public void Required_file_exists(string relativePath)
    {
        Assert.True(File.Exists(Path.Combine(ProjectGraph.RepositoryRoot, relativePath)), $"Missing {relativePath}");
    }
}
