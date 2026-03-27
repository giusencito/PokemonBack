using Application.Configurations;
using Application.Proxies.Pokemon.DTO;
using Microsoft.Extensions.Options;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Proxies.Pokemon
{
    public interface IPokemonListProxy
    {
        Task<PokemonListDTO<Element>> GetGenerations();
        Task<PokemonListDTO<Element>> GetMoveTargets();

        Task<PokemonListDTO<Element>> GetTypes();
    }
        
    public  class PokemonListProxy : IPokemonListProxy
    {
        private readonly APIPokemonConfig _apiConfig;

        public PokemonListProxy(IOptions<APIPokemonConfig> apiConfig
         )
        {
            _apiConfig = apiConfig.Value;
        }

        public async Task<PokemonListDTO<Element>> GetGenerations()
        {
            var adm = RestService.For<IPokemonAPI>(_apiConfig.UrlPokemon, new RefitSettings()
            {
            });
            var info = await adm.GetGenerations();
            return info;
        }

        public async Task<PokemonListDTO<Element>> GetMoveTargets()
        {
            var adm = RestService.For<IPokemonAPI>(_apiConfig.UrlPokemon, new RefitSettings()
            {
            });
            var info = await adm.GetMoveTargets();
            return info;
        }

        public async Task<PokemonListDTO<Element>> GetTypes()
        {
            var adm = RestService.For<IPokemonAPI>(_apiConfig.UrlPokemon, new RefitSettings()
            {
            });
            var info = await adm.GetTypes();
            return info;
        }
    }
}
