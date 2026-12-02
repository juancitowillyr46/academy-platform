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

    /// <summary>Lista cerrada: <c>text</c> + <c>check</c> en MAYÚSCULAS (el convertidor llega con HU-00.06).</summary>
    public static string InList(string column, params string[] values) =>
        $"{column} in ({string.Join(", ", values.Select(v => $"'{v}'"))})";
}
