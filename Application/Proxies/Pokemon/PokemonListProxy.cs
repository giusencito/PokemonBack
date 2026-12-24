using Application.Proxies.Pokemon.DTO;

namespace Application.Proxies.Pokemon
{
    public interface IPokemonListProxy
    {
        Task<PokemonListDTO<Element>> GetGenerations();
        Task<PokemonListDTO<Element>> GetMoveTargets();

        Task<PokemonListDTO<Element>> GetTypes();
    }

    internal class PokemonListProxy : IPokemonListProxy
    {
        // PokeAPI pagina de 20 en 20 por defecto.
        private const int Limit = 1000;

        private readonly IPokemonAPI _api;

        public PokemonListProxy(IPokemonAPI api)
        {
            _api = api;
        }

        public Task<PokemonListDTO<Element>> GetGenerations() => GetList("generation");

        public Task<PokemonListDTO<Element>> GetMoveTargets() => GetList("move-target");

        public Task<PokemonListDTO<Element>> GetTypes() => GetList("type");

        private Task<PokemonListDTO<Element>> GetList(string resource) =>
            PokemonApiCaller.CallAsync(resource,
                _ => _api.GetList(resource, Limit),
                x => x.results != null && x.results.Count > 0);
    }

    internal static class PokemonListExtensions
    {
        // Desde el 10000 PokeAPI usa ids para elementos especiales (tipos "unknown" y "shadow").
        private const int FirstSpecialId = 10000;

        public static List<int> GetNormalIds(this PokemonListDTO<Element> list) =>
            list.results
                .Select(x => int.Parse(x.url.TrimEnd('/').Split('/').Last()))
                .Where(id => id < FirstSpecialId)
                .Order()
                .ToList();
    }
}
