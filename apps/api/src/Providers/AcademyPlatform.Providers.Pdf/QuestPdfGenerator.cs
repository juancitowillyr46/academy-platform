using AcademyPlatform.Shared.Contracts;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AcademyPlatform.Providers.Pdf;

public sealed class QuestPdfGenerator : IPdfGenerator
{
    private const string Ink = "#17201B";
    private const string Muted = "#5B625E";
    private const string Accent = "#1D4ED8";
    private const string Danger = "#B42318";
    private const string DangerSoft = "#FCEBE9";
    private const string Surface = "#F1F3F2";
    private const string Line = "#CDD3CF";
    private const string RowLine = "#E3E7E5";
    private const float LabelWidth = 110;

    public byte[] Render(PdfDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return Document.Create(file => file.Page(page =>
            {
                page.Size(PageSizes.Letter);
                page.MarginHorizontal(44);
                page.MarginVertical(40);
                page.DefaultTextStyle(text => text.FontFamily("Public Sans").FontSize(11).LineHeight(1.35f).FontColor(Ink));
                page.Content().Column(content => Content(content, document));
                page.Footer().Element(footer => Footer(footer, document));
            }))
            .WithMetadata(new DocumentMetadata { Title = $"{document.Heading.Title} {document.Heading.Number}", Author = document.Issuer.Name })
            .GeneratePdf();
    }

    private static void Content(ColumnDescriptor content, PdfDocument document)
    {
        if (document.Notice is { } notice)
        {
            content.Item().PaddingBottom(14).Element(band => Notice(band, notice));
        }

        content.Item().Row(row =>
        {
            row.Spacing(24);
            row.RelativeItem().Column(issuer => Issuer(issuer, document.Issuer));
            row.AutoItem().Column(heading => Heading(heading, document.Heading));
        });
        content.Item().PaddingTop(16).PaddingBottom(12).LineHorizontal(2).LineColor(Ink);
        foreach (PdfField field in document.Fields)
        {
            content.Item().PaddingBottom(6).Row(row => Field(row, field));
        }

        content.Item().PaddingVertical(8).LineHorizontal(1).LineColor(Line);
        content.Item().Table(table => Table(table, document.Table));
        if (document.Summary is { } summary)
        {
            content.Item().PaddingTop(10).Background(Surface).CornerRadius(6).PaddingVertical(8).PaddingHorizontal(10).Row(row =>
            {
                row.RelativeItem().Text(summary.Label).FontColor(Muted);
                row.AutoItem().Text(summary.Value).Bold();
            });
        }
    }

    private static void Notice(IContainer band, PdfNotice notice) =>
        band.Background(DangerSoft).CornerRadius(6).PaddingVertical(8).PaddingHorizontal(12).Column(column =>
        {
            column.Item().Text(notice.Title).FontSize(15).Bold().FontColor(Danger);
            column.Item().Text(notice.Detail).FontColor(Danger);
        });

    private static void Issuer(ColumnDescriptor column, PdfIssuer issuer)
    {
        column.Item().Text(issuer.Name).FontSize(18).Bold();
        column.Item().Text(issuer.LegalName).SemiBold();
        foreach (string detail in issuer.Details)
        {
            column.Item().Text(detail).FontColor(Muted);
        }
    }

    private static void Heading(ColumnDescriptor column, PdfHeading heading)
    {
        column.Item().AlignRight().Text(heading.Title.ToUpperInvariant()).FontSize(15).Bold();
        column.Item().AlignRight().Text(heading.Number).FontSize(15).Bold().FontColor(Accent);
        column.Item().PaddingTop(10).AlignRight().Text(heading.Date.Label).FontColor(Muted);
        column.Item().AlignRight().Text(heading.Date.Value).SemiBold();
    }

    private static void Field(RowDescriptor row, PdfField field)
    {
        row.Spacing(12);
        row.ConstantItem(LabelWidth).Text(field.Label).FontColor(Muted);
        row.RelativeItem().Text(field.Value).SemiBold();
        if (field.Amount is { } amount)
        {
            TextBlockDescriptor text = row.AutoItem().Text(amount.Text).FontSize(18).Bold();
            if (amount.IsCrossedOut)
            {
                text.Strikethrough();
            }
        }
    }

    private static void Table(TableDescriptor table, PdfTable content)
    {
        table.ColumnsDefinition(columns =>
        {
            foreach (PdfColumn column in content.Columns)
            {
                columns.RelativeColumn(column.IsNumeric ? 2 : 3);
            }
        });
        table.Header(header =>
        {
            foreach (PdfColumn column in content.Columns)
            {
                Aligned(header.Cell().PaddingVertical(4), column).Text(column.Title).SemiBold().FontColor(Muted);
            }
        });
        foreach (IReadOnlyList<string> row in content.Rows)
        {
            foreach ((string text, PdfColumn column) in row.Zip(content.Columns))
            {
                Aligned(table.Cell().BorderTop(1).BorderColor(RowLine).PaddingVertical(5), column).Text(text);
            }
        }

        foreach ((string text, PdfColumn column) in content.Total.Zip(content.Columns))
        {
            Aligned(table.Cell().BorderTop(1).BorderColor(Ink).PaddingVertical(6), column).Text(text).Bold();
        }
    }

    private static IContainer Aligned(IContainer cell, PdfColumn column) => column.IsNumeric ? cell.AlignRight() : cell.PaddingRight(8);

    private static void Footer(IContainer footer, PdfDocument document) =>
        footer.BorderTop(1).BorderColor(Line).PaddingTop(10).Column(column =>
        {
            foreach (PdfField signature in document.Signatures)
            {
                column.Item().PaddingBottom(6).Text(text =>
                {
                    text.Span(signature.Label + " ").FontColor(Muted);
                    text.Span(signature.Value).SemiBold();
                });
            }

            if (document.Closing is { } closing)
            {
                column.Item().Text(closing).FontColor(Muted);
            }

            column.Item().Text(document.Disclaimer).SemiBold();
        });
}
