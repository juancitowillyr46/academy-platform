using System.Collections.Frozen;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Options;

namespace AcademyPlatform.Modules.Tenancy.Features.InvitePage;

/// <summary>Public configuration the page reads; only public values (HU-01.13).</summary>
public sealed record InvitePageConfig(string? SupabaseUrl, string? PublicKey, string? IosInstallUrl, string? AndroidInstallUrl);

/// <summary>
/// HU-01.13 (ADR 0034): the minimal web page the invitation link opens. The page is the same for every token
/// (the script reads it from the address), so nothing from the request is ever written into the HTML.
/// Files are embedded resources from a fixed list; they are not part of the API description.
/// </summary>
internal static class InvitePageEndpoint
{
    private const string ResourcePrefix = "InvitePage/";

    private static readonly FrozenDictionary<string, string> AssetTypes = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["app.js"] = "text/javascript; charset=utf-8",
        ["app.css"] = "text/css; charset=utf-8",
        ["public-sans-400.ttf"] = "font/ttf",
        ["public-sans-600.ttf"] = "font/ttf",
        ["public-sans-700.ttf"] = "font/ttf",
    }.ToFrozenDictionary(StringComparer.Ordinal);

    private static readonly Lazy<FrozenDictionary<string, byte[]>> Files = new(LoadFiles);

    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/invite/{token}", (HttpContext context, IOptions<InvitePageOptions> options) =>
            {
                SetCommonHeaders(context.Response);
                context.Response.Headers.ContentSecurityPolicy = ContentSecurityPolicy(options.Value);
                context.Response.Headers["Referrer-Policy"] = "no-referrer";
                return Results.Bytes(Files.Value["index.html"], "text/html; charset=utf-8");
            })
            .AllowAnonymous()
            .ExcludeFromDescription();

        app.MapGet("/invite/assets/config.json", (HttpContext context, IOptions<InvitePageOptions> options) =>
            {
                SetCommonHeaders(context.Response);
                InvitePageOptions value = options.Value;
                return Results.Json(new InvitePageConfig(
                    Configured(value.SupabaseUrl), Configured(value.PublicKey), Configured(value.IosInstallUrl), Configured(value.AndroidInstallUrl)));
            })
            .AllowAnonymous()
            .ExcludeFromDescription();

        app.MapGet("/invite/assets/{file}", (string file, HttpContext context) =>
            {
                if (!AssetTypes.TryGetValue(file, out string? contentType))
                {
                    return Results.NotFound();
                }

                SetCommonHeaders(context.Response);
                return Results.Bytes(Files.Value[file], contentType);
            })
            .AllowAnonymous()
            .ExcludeFromDescription();
    }

    private static void SetCommonHeaders(HttpResponse response)
    {
        response.Headers.CacheControl = "no-store";
        response.Headers.XContentTypeOptions = "nosniff";
    }

    private static string ContentSecurityPolicy(InvitePageOptions options)
    {
        Uri? supabase = InvitePageOptions.ToHttpUri(options.SupabaseUrl);
        string connect = supabase is null ? "'self'" : $"'self' {supabase.GetLeftPart(UriPartial.Authority)}";
        return "default-src 'none'; script-src 'self'; style-src 'self'; font-src 'self'; img-src 'self'; "
            + $"connect-src {connect}; base-uri 'none'; form-action 'none'; frame-ancestors 'none'";
    }

    private static string? Configured(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;

    private static FrozenDictionary<string, byte[]> LoadFiles()
    {
        var assembly = typeof(InvitePageEndpoint).Assembly;
        return AssetTypes.Keys.Append("index.html").ToFrozenDictionary(
            name => name,
            name =>
            {
                using Stream stream = assembly.GetManifestResourceStream(ResourcePrefix + name)
                    ?? throw new InvalidOperationException($"Missing embedded resource {ResourcePrefix}{name}.");
                using var buffer = new MemoryStream();
                stream.CopyTo(buffer);
                return buffer.ToArray();
            },
            StringComparer.Ordinal);
    }
}
