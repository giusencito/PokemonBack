using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries.PokemonDetail
{
    public record PokemonDetailDTO
    {
        public Guid Id { get;  set; }
        public string Name { get; set; } = string.Empty;
        public string Generation { get; set; } = string.Empty;
        public string Artwork { get;  set; } = string.Empty;
        public int HP { get;  set; }
        public int Attack { get;  set; }
        public int Special { get;  set; }
        public int Defense { get;  set; }
        public int SpecialDefense { get;  set; }
        public int Speed { get;  set; }
        public string Range { get;  set; } = string.Empty;
        public List<PokemonDetailTypeDTO> PokemonDetailTypes { get; set; } = new List<PokemonDetailTypeDTO>();

    }
    public record PokemonDetailTypeDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
    }
}
