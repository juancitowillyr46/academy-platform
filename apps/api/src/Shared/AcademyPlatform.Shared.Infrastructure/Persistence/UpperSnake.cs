using System.Collections.Concurrent;
using System.Text;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

/// <summary>Códigos UPPER_SNAKE de los enums (<c>PastDue</c> ↔ <c>PAST_DUE</c>), compartidos por la base y el JSON.</summary>
public static class UpperSnake
{
    private static readonly ConcurrentDictionary<Type, IReadOnlyList<string>> CodesByEnum = new();

    /// <summary>Convierte un nombre PascalCase en su código UPPER_SNAKE.</summary>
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

    /// <summary>Códigos de todos los valores de un enum, en el orden de declaración.</summary>
    public static IReadOnlyList<string> GetCodes(Type enumType)
    {
        ArgumentNullException.ThrowIfNull(enumType);
        return CodesByEnum.GetOrAdd(enumType, static type => [.. Enum.GetNames(type).Select(ToCode)]);
    }
}
