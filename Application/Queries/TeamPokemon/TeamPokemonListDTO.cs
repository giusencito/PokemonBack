using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries.TeamPokemon
{
    public record TeamPokemonListDTO
    {
        public Guid SpecieId { get;  set; }
        public string Name { get;  set; } = string.Empty;
        public string Artwork { get;  set; } = string.Empty;
        public int HP { get;  set; }
        public int Order { get; set; }
    }
}
