using System.Text.RegularExpressions;
using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.Conventions;

/// <summary>Enum and the text column whose <c>check</c> must list exactly its UPPER_SNAKE codes.</summary>
public sealed record EnumColumn(Type EnumType, string Table, string Column);

/// <summary>Real enum/column pairs. Each story that creates a table with an enum adds its pair here.</summary>
public static class EnumColumns
{
    public static IReadOnlyList<EnumColumn> All { get; } =
    [
        new(typeof(BusinessType), "tenants", "business_type"),
        new(typeof(ConceptCategory), "billing_concepts", "category"),
        new(typeof(BillingPeriod), "billing_concepts", "billing_period"),
        new(typeof(EnrollmentStatus), "enrollments", "status"),
        new(typeof(ChargeStatus), "charges", "status"),
        new(typeof(PaymentMethod), "payments", "method"),
        new(typeof(PaymentStatus), "payments", "status"),
        new(typeof(TenantStatus), "tenants", "status"),
        new(typeof(MemberRole), "tenant_members", "role"),
        new(typeof(MemberStatus), "tenant_members", "status"),
        new(typeof(InvitationRole), "tenant_invitations", "role"),
        new(typeof(AuditActorType), "audit_logs", "actor_type"),
        new(typeof(AuditAction), "audit_logs", "action"),
        new(typeof(TaxIdType), "tenant_legal_profiles", "tax_id_type"),
        new(typeof(TaxRegime), "tenant_legal_profiles", "tax_regime"),
        new(typeof(InvoicingProvider), "tenant_legal_profiles", "invoicing_provider"),
        new(typeof(DocumentType), "people", "document_type"),
        new(typeof(DominantFoot), "players", "dominant_foot"),
        new(typeof(Gender), "people", "gender"),
        new(typeof(PlayerStatus), "players", "status"),
        new(typeof(Position), "player_positions", "position"),
        new(typeof(InvoiceDocumentType), "guardians", "invoice_document_type"),
        new(typeof(NotifyChannel), "guardians", "notify_channel"),
        new(typeof(Relationship), "guardian_links", "relationship"),
        new(typeof(ConsentPurpose), "data_consents", "purpose"),
        new(typeof(ConsentChannel), "data_consents", "channel"),
    ];
}

/// <summary>Compares each enum's codes with its column's <c>check</c> (<c>pg_get_constraintdef</c>).</summary>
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

    /// <summary>Returns one message per difference; empty if everything matches.</summary>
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
                differences.Add($"{name}: the column has no check.");
                continue;
            }

            var inCheck = checks.SelectMany(c => Literal().Matches(c).Select(m => m.Groups[1].Value)).ToHashSet(StringComparer.Ordinal);
            var inEnum = UpperSnake.GetCodes(item.EnumType).ToHashSet(StringComparer.Ordinal);
            foreach (string missing in inEnum.Except(inCheck).Order(StringComparer.Ordinal))
            {
                differences.Add($"{name}: '{missing}' is in the enum but not in the check.");
            }

            foreach (string extra in inCheck.Except(inEnum).Order(StringComparer.Ordinal))
            {
                differences.Add($"{name}: '{extra}' is in the check but not in the enum.");
            }
        }

        return differences;
    }
}
