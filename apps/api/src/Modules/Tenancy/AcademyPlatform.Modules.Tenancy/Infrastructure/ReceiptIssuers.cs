using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Modules.Tenancy.Domain;
using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Tenancy.Infrastructure;

/// <summary>Reads <c>receipt_issuer</c>: RLS hides the legal data from STAFF.</summary>
public sealed class ReceiptIssuers(AppDbContext db) : IReceiptIssuers
{
    private static readonly Error LegalProfileRequired = new(
        "LEGAL_PROFILE_REQUIRED", "Faltan los datos legales", "El administrador(a) principal debe completar los datos legales de la academia para entregar recibos.", StatusCodes.Status409Conflict);

    public async Task<Result<ReceiptIssuer>> CurrentAsync(CancellationToken ct)
    {
        List<Row> rows = await db.Database
            .SqlQuery<Row>($"select display_name, legal_name, tax_id_type, tax_id, tax_id_dv, address, city_code, phone, email, receipt_footer from public.receipt_issuer()")
            .ToListAsync(ct);
        return rows is [var issuer]
            ? new ReceiptIssuer(
                DisplayName: issuer.DisplayName,
                LegalName: issuer.LegalName,
                TaxId: TaxIdText.Of(Enum.Parse<TaxIdType>(issuer.TaxIdType, ignoreCase: true), issuer.TaxId, issuer.TaxIdDv),
                Address: issuer.Address,
                City: Municipalities.NameOf(issuer.CityCode),
                Phone: issuer.Phone,
                Email: issuer.Email,
                Footer: issuer.ReceiptFooter)
            : LegalProfileRequired;
    }

    internal sealed record Row(
        string DisplayName, string LegalName, string TaxIdType, string TaxId, string? TaxIdDv, string Address, string CityCode, string? Phone, string Email, string? ReceiptFooter);
}
