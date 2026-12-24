using Application.Proxies.Pokemon.DTO;
using Refit;

namespace Application.Proxies.Pokemon
{
    internal interface IPokemonAPI
    {
        [Get("/{resource}/{key}")]
        Task<T> Get<T>(string resource, string key, [Property(TrailingSlashHandler.PropertyName)] bool trailingSlash);

        [Get("/{resource}")]
        Task<PokemonListDTO<Element>> GetList(string resource, int limit);
    }
}
