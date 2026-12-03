using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

public static class ModelBuilderExtensions
{
    /// <summary>Applies <see cref="UpperSnakeEnumConverter{T}"/> to every enum property (required or optional) of the model.</summary>
    public static ModelBuilder ApplyUpperSnakeEnums(this ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                Type enumType = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
                if (enumType.IsEnum)
                {
                    var converter = (ValueConverter)Activator.CreateInstance(typeof(UpperSnakeEnumConverter<>).MakeGenericType(enumType))!;
                    property.SetValueConverter(converter);
                }
            }
        }

        return modelBuilder;
    }
}
