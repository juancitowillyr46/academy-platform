namespace AcademyPlatform.Shared.Contracts;

/// <summary>PDF port: modules say what the document contains and do not know the library that draws it.</summary>
public interface IPdfGenerator
{
    public byte[] Render(PdfDocument document);
}
