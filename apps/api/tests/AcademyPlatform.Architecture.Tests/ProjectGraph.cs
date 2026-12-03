using System.Xml.Linq;

namespace AcademyPlatform.Architecture.Tests;

/// <summary>Graph of references between projects, read from the .csproj files (project name → referenced projects).</summary>
internal static class ProjectGraph
{
    public static string RepositoryRoot { get; } = FindRepositoryRoot();

    public static string ApiRoot => Path.Combine(RepositoryRoot, "apps", "api");

    public static IReadOnlyDictionary<string, IReadOnlySet<string>> Load()
    {
        var graph = new Dictionary<string, IReadOnlySet<string>>(StringComparer.Ordinal);
        foreach (string file in Directory.EnumerateFiles(ApiRoot, "*.csproj", SearchOption.AllDirectories))
        {
            string name = Path.GetFileNameWithoutExtension(file);
            var references = XDocument.Load(file)
                .Descendants("ProjectReference")
                .Select(e => Path.GetFileNameWithoutExtension(((string?)e.Attribute("Include") ?? string.Empty).Replace('\\', '/')))
                .ToHashSet(StringComparer.Ordinal);
            graph[name] = references;
        }

        return graph;
    }

    private static string FindRepositoryRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "apps", "api", "AcademyPlatform.slnx")))
            {
                return dir.FullName;
            }

            dir = dir.Parent;
        }

        throw new InvalidOperationException("Repository root not found (apps/api/AcademyPlatform.slnx).");
    }
}
