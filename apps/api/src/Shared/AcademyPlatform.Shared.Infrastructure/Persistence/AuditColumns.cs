using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

/// <summary>Columns from 5.2: <c>created_at</c>/<c>updated_at</c> with a database default. The interceptor fills them (HU-00.05).</summary>
public static class AuditColumns
{
    public static void ConfigureAudit<T>(this EntityTypeBuilder<T> builder, bool withUpdate = true)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.Property<DateTimeOffset>("CreatedAt").HasDefaultValueSql("now()");
        if (withUpdate)
        {
            builder.Property<DateTimeOffset>("UpdatedAt").HasDefaultValueSql("now()");
        }
    }

    /// <summary>Closed list: <c>text</c> + <c>check</c> in UPPERCASE (the converter maps the C# enum to its code).</summary>
    public static string InList<TEnum>(string column)
        where TEnum : struct, Enum =>
        $"{column} in ({string.Join(", ", UpperSnake.GetCodes(typeof(TEnum)).Select(v => $"'{v}'"))})";
}
