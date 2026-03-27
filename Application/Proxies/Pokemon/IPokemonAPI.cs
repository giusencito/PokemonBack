using Application.Proxies.Pokemon.DTO;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Proxies.Pokemon
{
    internal interface IPokemonAPI
    {
        [Get("/pokemon/{name}")]
        Task<PokemonSpecieDTO> GetPokemonByName([Query] string name);

        [Get("/pokemon/{id}")]
        Task<PokemonSpecieDTO> GetPokemonById([Query] int id);
        [Get("/pokemon-species/{id}")]
        Task<PokemonSelectSpecieDTO> GetSpecieById([Query] int id);

        [Get("/generation/{id}")]
        Task<PokemonGenerationDTO> GetGenerationById([Query] int  id);

        [Get("/generation")]
        Task<PokemonListDTO<Element>> GetGenerations();

        [Get("/type/{id}")]
        Task<PokemonTypeDTO> GetTypeById([Query] int id);

        [Get("/type")]
        Task<PokemonListDTO<Element>> GetTypes();
        [Get("/move-target/{id}")]
        Task<PokemonTargetDamageDTO> GetMoveTargetById([Query] int id);

        [Get("/move-target")]
        Task<PokemonListDTO<Element>> GetMoveTargets();

        [Get("/move/{id}")]
        Task<PokemonMoveDTO> GetMoveById([Query] int id);
    }
}
