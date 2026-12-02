using System.Text.RegularExpressions;
using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.Conventions;

/// <summary>Enum y la columna de texto cuyo <c>check</c> debe listar exactamente sus códigos UPPER_SNAKE.</summary>
public sealed record EnumColumn(Type EnumType, string Table, string Column);

/// <summary>Pares enum/columna reales. Cada historia que crea una tabla con un enum agrega aquí su par.</summary>
public static class EnumColumns
{
    public static IReadOnlyList<EnumColumn> All { get; } =
    [
        new(typeof(BusinessType), "tenants", "business_type"),
        new(typeof(TenantStatus), "tenants", "status"),
        new(typeof(MemberRole), "tenant_members", "role"),
        new(typeof(MemberStatus), "tenant_members", "status"),
        new(typeof(InvitationRole), "tenant_invitations", "role"),
        new(typeof(AuditActorType), "audit_logs", "actor_type"),
        new(typeof(AuditAction), "audit_logs", "action"),
        new(typeof(TaxIdType), "tenant_legal_profiles", "tax_id_type"),
        new(typeof(TaxRegime), "tenant_legal_profiles", "tax_regime"),
        new(typeof(InvoicingProvider), "tenant_legal_profiles", "invoicing_provider"),
    ];
}

/// <summary>Compara los códigos de cada enum con el <c>check</c> de su columna (<c>pg_get_constraintdef</c>).</summary>
public static partial class EnumCheckVerifier
{
    private const string Sql = """
        select pg_get_constraintdef(c.oid)
        from pg_constraint c
        join pg_class t on t.oid = c.conrelid
        join pg_attribute a on a.attrelid = t.oid and a.attnum = c.conkey[1]
        where c.contype = 'c' and array_length(c.conkey, 1) = 1
          and t.relname = @table and a.attname = @column
        """;

    [GeneratedRegex("'([A-Z0-9_]+)'")]
    private static partial Regex Literal();

    /// <summary>Devuelve un mensaje por cada diferencia; vacío si todo coincide.</summary>
    public static async Task<IReadOnlyList<string>> VerifyAsync(NpgsqlConnection connection, IEnumerable<EnumColumn> columns)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(columns);
        var differences = new List<string>();
        foreach (EnumColumn item in columns)
        {
            var checks = new List<string>();
            await using var command = new NpgsqlCommand(Sql, connection);
            command.Parameters.AddWithValue("table", item.Table);
            command.Parameters.AddWithValue("column", item.Column);
            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    checks.Add(reader.GetString(0));
                }
            }

            string name = $"{item.EnumType.Name} vs {item.Table}.{item.Column}";
            if (checks.Count == 0)
            {
                differences.Add($"{name}: la columna no tiene un check.");
                continue;
            }

            var inCheck = checks.SelectMany(c => Literal().Matches(c).Select(m => m.Groups[1].Value)).ToHashSet(StringComparer.Ordinal);
            var inEnum = UpperSnake.GetCodes(item.EnumType).ToHashSet(StringComparer.Ordinal);
            foreach (string missing in inEnum.Except(inCheck).Order(StringComparer.Ordinal))
            {
                differences.Add($"{name}: '{missing}' está en el enum pero no en el check.");
            }

            foreach (string extra in inCheck.Except(inEnum).Order(StringComparer.Ordinal))
            {
                differences.Add($"{name}: '{extra}' está en el check pero no en el enum.");
            }
        }

        return differences;
    }
}
