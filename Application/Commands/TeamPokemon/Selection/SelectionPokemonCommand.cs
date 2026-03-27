using Common.Core.Base;
using Common.Core.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.TeamPokemon.Selection
{
    public record SelectionPokemonCommand : IRequest<ResultT<BaseResponseDTO>>
    {
        public Guid TeamId { get; set; }
        public List<PokemonSelector> Pokemons { get; set; } = new List<PokemonSelector>();
    }
    public class PokemonSelector
    {
        public Guid Id { get; set; }

        public byte Order { get; set; }
    }
}
