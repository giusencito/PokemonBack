using Application.Queries.PokemonDetail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries.PokemonList
{
    public record PokemonListDTO
    {
        public Guid Id { get;  set; }
        public string Name { get;  set; } = string.Empty;
        public string Artwork { get;  set; } = string.Empty;
        public List<PokemonListTypeDTO> Types { get; set; } = new List<PokemonListTypeDTO>();
    }
    public record PokemonListTypeDTO
    {
        public string Name { get;  set; } = string.Empty;
        public string Color { get;  set; } = "";
    }
}
