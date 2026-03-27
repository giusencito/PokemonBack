using Application.Configurations;
using Application.Proxies.Pokemon.DTO;
using Microsoft.Extensions.Options;
using Refit;
using System.Xml.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;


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
    public class PokemonProxy : IPokemonProxy
    {
        private readonly APIPokemonConfig  _apiConfig;

        public PokemonProxy(IOptions<APIPokemonConfig> apiConfig
         )
        {
            _apiConfig = apiConfig.Value;
        }

        public async Task<PokemonGenerationDTO> GetGeneration(int id)
        {
           
            var adm = RestService.For<IPokemonAPI>(_apiConfig.UrlPokemon, new RefitSettings()
            {
            });
            var info = await adm.GetGenerationById(id);
            return info;
        }

        public async Task<PokemonMoveDTO> GetMoveBy(int id)
        {
            var adm = RestService.For<IPokemonAPI>(_apiConfig.UrlPokemon, new RefitSettings()
            {
            });
            var info = await adm.GetMoveById(id);
            return info;
        }

        public async Task<PokemonTargetDamageDTO> GetMoveTarget(int id)
        {
            var adm = RestService.For<IPokemonAPI>(_apiConfig.UrlPokemon, new RefitSettings()
            {
            });
            var info = await adm.GetMoveTargetById(id);
            return info;
        }

        public async Task<PokemonSpecieDTO> GetPokemon(string name)
        {
            var adm = RestService.For<IPokemonAPI>(_apiConfig.UrlPokemon, new RefitSettings()
            {
            });
            var info = await adm.GetPokemonByName(name);
            return info;
        }

        public async Task<PokemonSpecieDTO> GetPokemonById(int id)
        {
            var adm = RestService.For<IPokemonAPI>(_apiConfig.UrlPokemon, new RefitSettings()
            {
            });
            var info = await adm.GetPokemonById(id);
            return info;
        }

        public async Task<PokemonSelectSpecieDTO> GetSpecie(int id)
        {
            var adm = RestService.For<IPokemonAPI>(_apiConfig.UrlPokemon, new RefitSettings()
            {
            });
            var info = await adm.GetSpecieById(id);
            return info;
        }

        public async Task<PokemonTypeDTO> GetType(int id)
        {
            var adm = RestService.For<IPokemonAPI>(_apiConfig.UrlPokemon, new RefitSettings()
            {
            });
            var info = await adm.GetTypeById(id);
            return info;
        }
    }
}
