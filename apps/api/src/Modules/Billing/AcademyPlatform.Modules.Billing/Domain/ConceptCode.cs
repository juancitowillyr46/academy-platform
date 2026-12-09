using System.Globalization;
using System.Text;

namespace AcademyPlatform.Modules.Billing.Domain;

/// <summary>The code of a concept, made from its name (HU-04.01): "Mensualidad Sub-10" gives MENSUALIDAD_SUB_10.</summary>
internal static class ConceptCode
{
    private const string WhenNameHasNoLetters = "CONCEPT";

    public static string From(string name)
    {
        var code = new StringBuilder(name.Length);
        foreach (char c in name.Normalize(NormalizationForm.FormD))
        {
            if (char.IsAsciiLetterOrDigit(c))
            {
                code.Append(char.ToUpperInvariant(c));
            }
            else if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && code.Length > 0 && code[^1] != '_')
            {
                code.Append('_');
            }
        }

        string result = code.ToString().TrimEnd('_');
        return result.Length > 0 ? result : WhenNameHasNoLetters;
    }

    /// <summary>The code itself, or the first free one with a suffix: _2, _3...</summary>
    public static string FirstFree(string code, IReadOnlyCollection<string> taken)
    {
        string candidate = code;
        for (int suffix = 2; taken.Contains(candidate); suffix++)
        {
            candidate = string.Create(CultureInfo.InvariantCulture, $"{code}_{suffix}");
        }

        return candidate;
    }
}
