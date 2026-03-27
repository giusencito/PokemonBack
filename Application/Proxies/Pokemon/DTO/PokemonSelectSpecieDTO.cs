using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Proxies.Pokemon.DTO
{
    public record PokemonSelectSpecieDTO
    {
      
        public EvolutionChain evolution_chain { get; set; }
        public EvolvesFromSpecies evolves_from_species { get; set; }
        public bool forms_switchable { get; set; }
        public Generation generation { get; set; }
        public int id { get; set; }
        public bool is_baby { get; set; }
        public bool is_legendary { get; set; }
        public bool is_mythical { get; set; }
        public string name { get; set; } = string.Empty;
    }
    public class EvolvesFromSpecies
    {
        public string name { get; set; } = string.Empty;
        public string url { get; set; } = string.Empty;
    }

    public class EvolutionChain
    {
        public string url { get; set; } = string.Empty;
    }
    public class Generation
    {
        public string name { get; set; } = string.Empty;        
        public string url { get; set; } = string.Empty;
    }
}
