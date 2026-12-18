namespace AcademyPlatform.Shared.Contracts;

/// <summary>A one-table letter-size document. Every text arrives already formatted.</summary>
public sealed record PdfDocument(
    PdfIssuer Issuer,
    PdfHeading Heading,
    PdfNotice? Notice,
    IReadOnlyList<PdfField> Fields,
    PdfTable Table,
    PdfField? Summary,
    IReadOnlyList<PdfField> Signatures,
    string? Closing,
    string Disclaimer);

public sealed record PdfIssuer(string Name, string LegalName, IReadOnlyList<string> Details);

public sealed record PdfHeading(string Title, string Number, PdfField Date);

/// <summary>A red band above the content: the document is no longer valid.</summary>
public sealed record PdfNotice(string Title, string Detail);

public sealed record PdfField(string Label, string Value, PdfAmount? Amount = null);

public sealed record PdfAmount(string Text, bool IsCrossedOut);

public sealed record PdfTable(IReadOnlyList<PdfColumn> Columns, IReadOnlyList<IReadOnlyList<string>> Rows, IReadOnlyList<string> Total);

public sealed record PdfColumn(string Title, bool IsNumeric = false);
