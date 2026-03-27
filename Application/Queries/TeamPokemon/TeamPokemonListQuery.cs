using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries.TeamPokemon
{
    public record TeamPokemonListQuery : IRequest<IEnumerable<TeamPokemonListDTO>>
    {
        public TeamPokemonListQuery(Guid TeamId) {
          this.TeamId = TeamId;
        }
        public Guid TeamId { get; set; }
    }
}
