using System.Text.RegularExpressions;

namespace AcademyPlatform.Architecture.Tests;

/// <summary>
/// HU-01.13: the invitation page keeps the session only in memory and writes API data as text.
/// Its script may not use browser storage, cookies, <c>innerHTML</c>/<c>outerHTML</c>, <c>insertAdjacentHTML</c>,
/// <c>document.write</c>, <c>eval</c> or <c>new Function</c>.
/// </summary>
internal static partial class InvitePageScriptRules
{
    public static string ScriptPath => Path.Combine(
        ProjectGraph.ApiRoot, "src", "Modules", "Tenancy", "AcademyPlatform.Modules.Tenancy", "Features", "InvitePage", "Assets", "app.js");

    [GeneratedRegex(@"localStorage|sessionStorage|document\.cookie|innerHTML|outerHTML|insertAdjacentHTML|document\.write|\beval\s*\(|new\s+Function\s*\(")]
    private static partial Regex Forbidden();

    public static IEnumerable<string> ValidateSource(string path, IReadOnlyList<string> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        for (int i = 0; i < lines.Count; i++)
        {
            if (Forbidden().IsMatch(lines[i]))
            {
                yield return $"{path}:{i + 1}: the invitation page keeps the session in memory and writes API data with textContent (HU-01.13).";
            }
        }
    }
}
