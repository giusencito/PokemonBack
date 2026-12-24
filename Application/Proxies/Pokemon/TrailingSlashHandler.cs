namespace Application.Proxies.Pokemon
{
    /// <summary>
    /// Añade la barra final a la URL cuando se pide. Refit la elimina de las rutas, y PokeAPI guarda
    /// "move/206" y "move/206/" por separado en su caché: si una está dañada, la otra suele estar bien.
    /// </summary>
    internal class TrailingSlashHandler : DelegatingHandler
    {
        public const string PropertyName = "PokemonApi.TrailingSlash";

        private static readonly HttpRequestOptionsKey<object> Key = new(PropertyName);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri != null && request.Options.TryGetValue(Key, out var value) && value is true)
            {
                var uri = new UriBuilder(request.RequestUri);
                uri.Path = uri.Path.TrimEnd('/') + "/";
                request.RequestUri = uri.Uri;
            }
            return base.SendAsync(request, cancellationToken);
        }
    }
}
