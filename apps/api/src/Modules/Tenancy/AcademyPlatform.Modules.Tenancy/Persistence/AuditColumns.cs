using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Tenancy.Persistence;

/// <summary>Columnas de 5.2: <c>created_at</c>/<c>updated_at</c> con default de la base. Las llena el interceptor (HU-00.05).</summary>
internal static class AuditColumns
{
    public static void ConfigureAudit<T>(this EntityTypeBuilder<T> builder, bool withUpdate = true)
        where T : class
    {
        builder.Property<DateTimeOffset>("CreatedAt").HasDefaultValueSql("now()");
        if (withUpdate)
        {
            builder.Property<DateTimeOffset>("UpdatedAt").HasDefaultValueSql("now()");
        }
    }

    /// <summary>Lista cerrada: <c>text</c> + <c>check</c> en MAYÚSCULAS (el convertidor mapea el enum C# al código).</summary>
    public static string InList<TEnum>(string column)
        where TEnum : struct, Enum =>
        $"{column} in ({string.Join(", ", UpperSnake.GetCodes(typeof(TEnum)).Select(v => $"'{v}'"))})";
}
