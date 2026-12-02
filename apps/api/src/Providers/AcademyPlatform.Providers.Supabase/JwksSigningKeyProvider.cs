using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Tokens;

namespace AcademyPlatform.Providers.Supabase;

/// <summary>Descarga y guarda en caché las claves públicas (JWKS) del emisor de Supabase.</summary>
internal sealed class JwksSigningKeyProvider
{
    private readonly ConfigurationManager<JsonWebKeySet> _manager;

    public JwksSigningKeyProvider(string issuer)
    {
        Uri jwksUri = new($"{issuer.TrimEnd('/')}/.well-known/jwks.json");
        bool requireHttps = !jwksUri.IsLoopback;
        _manager = new ConfigurationManager<JsonWebKeySet>(
            jwksUri.AbsoluteUri,
            new JwksRetriever(),
            new HttpDocumentRetriever { RequireHttps = requireHttps });
    }

    public IEnumerable<SecurityKey> GetKeys()
    {
        JsonWebKeySet set = _manager.GetConfigurationAsync(CancellationToken.None).GetAwaiter().GetResult();
        return set.GetSigningKeys();
    }

    private sealed class JwksRetriever : IConfigurationRetriever<JsonWebKeySet>
    {
        public async Task<JsonWebKeySet> GetConfigurationAsync(string address, IDocumentRetriever retriever, CancellationToken cancel)
        {
            string json = await retriever.GetDocumentAsync(address, cancel);
            return new JsonWebKeySet(json);
        }
    }
}
