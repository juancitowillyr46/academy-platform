using System.Text.Json;
using System.Text.Json.Serialization;
using AcademyPlatform.Shared.Infrastructure.Persistence;

namespace AcademyPlatform.Shared.Infrastructure.Http;

/// <summary>Lee y escribe los enums como <c>"PAST_DUE"</c>, igual que la base de datos.</summary>
public sealed class UpperSnakeEnumJsonConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
    {
        ArgumentNullException.ThrowIfNull(typeToConvert);
        return typeToConvert.IsEnum;
    }

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(typeToConvert);
        return (JsonConverter)Activator.CreateInstance(typeof(EnumConverter<>).MakeGenericType(typeToConvert))!;
    }

    private sealed class EnumConverter<T> : JsonConverter<T>
        where T : struct, Enum
    {
        private static readonly Dictionary<string, T> ValueByCode = Enum.GetValues<T>().ToDictionary(v => UpperSnake.ToCode(v.ToString()), v => v, StringComparer.Ordinal);

        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string? code = reader.TokenType == JsonTokenType.String ? reader.GetString() : null;
            return code is not null && ValueByCode.TryGetValue(code, out T value)
                ? value
                : throw new JsonException($"El valor no es válido para {typeof(T).Name}.");
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
            writer.WriteStringValue(UpperSnake.ToCode(value.ToString()));
    }
}
