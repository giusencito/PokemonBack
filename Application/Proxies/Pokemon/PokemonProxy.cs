using Application.Proxies.Pokemon.DTO;


namespace Application.Proxies.Pokemon
{
    public interface IPokemonProxy
    {
        Task<PokemonSpecieDTO> GetPokemon( string name);
        Task<PokemonSpecieDTO> GetPokemonById( int id);
        Task<PokemonSelectSpecieDTO> GetSpecie( int id);
        Task<PokemonGenerationDTO> GetGeneration( int id);
        Task<PokemonTypeDTO> GetType(int id);
        Task<PokemonTargetDamageDTO> GetMoveTarget(int id);
        Task<PokemonMoveDTO> GetMoveBy(int id);
    }
    internal class PokemonProxy : IPokemonProxy
    {
        private readonly IPokemonAPI _api;

        public PokemonProxy(IPokemonAPI api)
        {
            _api = api;
        }

        public Task<PokemonGenerationDTO> GetGeneration(int id) =>
            Get<PokemonGenerationDTO>("generation", id.ToString(), x => x.id == id);

        public Task<PokemonMoveDTO> GetMoveBy(int id) =>
            Get<PokemonMoveDTO>("move", id.ToString(), x => x.id == id);

        public Task<PokemonTargetDamageDTO> GetMoveTarget(int id) =>
            Get<PokemonTargetDamageDTO>("move-target", id.ToString(), x => x.id == id);

        public Task<PokemonSpecieDTO> GetPokemon(string name) =>
            Get<PokemonSpecieDTO>("pokemon", name, x => x.id > 0);

        public Task<PokemonSpecieDTO> GetPokemonById(int id) =>
            Get<PokemonSpecieDTO>("pokemon", id.ToString(), x => x.id == id);

        public Task<PokemonSelectSpecieDTO> GetSpecie(int id) =>
            Get<PokemonSelectSpecieDTO>("pokemon-species", id.ToString(), x => x.id == id);

        public Task<PokemonTypeDTO> GetType(int id) =>
            Get<PokemonTypeDTO>("type", id.ToString(), x => x.id == id);

        private Task<T> Get<T>(string resource, string key, Func<T, bool> isValid) =>
            PokemonApiCaller.CallAsync($"{resource}/{key}",
                trailingSlash => _api.Get<T>(resource, key, trailingSlash),
                isValid);
    }
}
