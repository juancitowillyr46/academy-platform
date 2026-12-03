using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

/// <summary>Stores an enum as UPPER_SNAKE text; never the number. The dictionaries are computed once per enum.</summary>
public sealed class UpperSnakeEnumConverter<T>()
    : ValueConverter<T, string>(value => ToCode(value), code => FromCode(code))
    where T : struct, Enum
{
    private static readonly Dictionary<T, string> CodeByValue = Enum.GetValues<T>().ToDictionary(v => v, v => UpperSnake.ToCode(v.ToString()));
    private static readonly Dictionary<string, T> ValueByCode = CodeByValue.ToDictionary(p => p.Value, p => p.Key, StringComparer.Ordinal);

    private static string ToCode(T value) =>
        CodeByValue.TryGetValue(value, out string? code)
            ? code
            : throw new InvalidOperationException($"The value '{value}' is not valid for the enum {typeof(T).Name}.");

    private static T FromCode(string code) =>
        ValueByCode.TryGetValue(code, out T value)
            ? value
            : throw new InvalidOperationException($"The value '{code}' is not valid for the enum {typeof(T).Name}.");
}
