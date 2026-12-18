using System.Collections.Concurrent;
using System.Text;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

/// <summary>UPPER_SNAKE codes of the enums (<c>PastDue</c> ↔ <c>PAST_DUE</c>), shared by the database and JSON.</summary>
public static class UpperSnake
{
    private static readonly ConcurrentDictionary<Type, IReadOnlyList<string>> CodesByEnum = new();

    public static string ToCode(string pascalName)
    {
        ArgumentNullException.ThrowIfNull(pascalName);
        var builder = new StringBuilder(pascalName.Length + 4);
        for (int i = 0; i < pascalName.Length; i++)
        {
            char current = pascalName[i];
            if (i > 0 && char.IsUpper(current) && (!char.IsUpper(pascalName[i - 1]) || (i + 1 < pascalName.Length && char.IsLower(pascalName[i + 1]))))
            {
                builder.Append('_');
            }

            builder.Append(char.ToUpperInvariant(current));
        }

        return builder.ToString();
    }

    public static IReadOnlyList<string> GetCodes(Type enumType)
    {
        ArgumentNullException.ThrowIfNull(enumType);
        return CodesByEnum.GetOrAdd(enumType, static type => [.. Enum.GetNames(type).Select(ToCode)]);
    }
}
