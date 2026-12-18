using System.Reflection;
using AcademyPlatform.Shared.Contracts;
using Microsoft.Extensions.DependencyInjection;
using QuestPDF;
using QuestPDF.Drawing;
using QuestPDF.Infrastructure;

namespace AcademyPlatform.Providers.Pdf;

public static class PdfExtensions
{
    public static IServiceCollection AddPdf(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        Settings.License = LicenseType.Community;
        Settings.UseSystemFonts = false;
        RegisterEmbeddedFonts();
        return services.AddSingleton<IPdfGenerator, QuestPdfGenerator>();
    }

    private static void RegisterEmbeddedFonts()
    {
        Assembly assembly = typeof(PdfExtensions).Assembly;
        foreach (string name in assembly.GetManifestResourceNames().Where(n => n.EndsWith(".ttf", StringComparison.Ordinal)))
        {
            using Stream font = assembly.GetManifestResourceStream(name)!;
            FontManager.RegisterFontFromStream(font);
        }
    }
}
