using AcademyPlatform.Modules.Billing.Domain;
using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Contracts;

namespace AcademyPlatform.Modules.Billing.Features.GetReceipt;

internal static class ReceiptLayout
{
    private static readonly PdfColumn[] Columns = [new("Jugador"), new("Concepto"), new("Abono", IsNumeric: true), new("Saldo", IsNumeric: true)];

    public static PdfDocument Of(PaymentResponse payment, string? payerDocument, ReceiptIssuer issuer, TimeZoneInfo zone) => new(
        Issuer: new PdfIssuer(issuer.DisplayName, issuer.LegalName,
        [
            issuer.TaxId,
            Joined(issuer.Address, issuer.City),
            Joined(issuer.Phone is { } phone ? $"Tel. {ReceiptText.Phone(phone)}" : null, issuer.Email),
        ]),
        Heading: new PdfHeading("Recibo de caja", $"N.º {payment.ReceiptCode}", new PdfField("Fecha", ReceiptText.DayWithTime(payment.PaidOn, payment.RegisteredAt, zone))),
        Notice: payment.Reversal is { } reversal ? VoidNotice(reversal, zone) : null,
        Fields:
        [
            new PdfField("Recibido de", Joined(payment.Payer.FullName, payerDocument)),
            new PdfField("La suma de", AmountInWords.Of(payment.Amount), new PdfAmount(ReceiptText.Money(payment.Amount), IsCrossedOut: payment.Reversal is not null)),
            new PdfField("Medio de pago", Joined(LabelOf(payment.Method), payment.Reference is { } reference ? $"Ref. {reference}" : null)),
        ],
        Table: new PdfTable(Columns, [.. payment.Allocations.Select(RowOf)], ["", "Total", ReceiptText.Money(payment.Amount), ""]),
        Summary: payment.Reversal is null ? new PdfField("Total que queda pendiente", ReceiptText.Money(payment.PendingAfter)) : null,
        Signatures: payment.RegisteredByName is { } registeredBy ? [new PdfField("Registrado por", registeredBy)] : [],
        Closing: issuer.Footer,
        Disclaimer: "Este documento no es factura de venta.");

    private static PdfNotice VoidNotice(PaymentReversalResponse reversal, TimeZoneInfo zone)
    {
        string author = reversal.ReversedByName is { } name ? $" por {name}" : "";
        return new PdfNotice("RECIBO ANULADO", $"El {ReceiptText.Day(reversal.ReversedAt, zone)}{author}: {reversal.Reason}");
    }

    private static string[] RowOf(PaymentAllocationResponse allocation) =>
        [allocation.PlayerName ?? "", allocation.Description, ReceiptText.Money(allocation.Amount), ReceiptText.Money(allocation.BalanceAfter)];

    private static string Joined(params string?[] parts) => string.Join(" · ", parts.Where(p => !string.IsNullOrEmpty(p)));

    private static string LabelOf(PaymentMethod method) => method switch
    {
        PaymentMethod.Cash => "Efectivo",
        PaymentMethod.Transfer => "Transferencia",
        PaymentMethod.Nequi => "Nequi",
        PaymentMethod.Daviplata => "Daviplata",
        PaymentMethod.Card => "Tarjeta",
        _ => throw new ArgumentOutOfRangeException(nameof(method), method, "Payment method without a label."),
    };
}
