using Domain.MoveAggregate;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Proxies.Pokemon.DTO
{
    public record PokemonSpecieDTO
    {
     
        public int height { get; set; }
      
        public int id { get; set; }
        public List<Move> moves { get; set; }
        public string name { get; set; }
        public int order { get; set; }
        public Species species { get; set; }
        public Sprites sprites { get; set; }
        public List<StatSpecie> stats { get; set; }
        public List<TypeSlot> types { get; set; }
        public int weight { get; set; }
    }

    public class Move
    {
        public Move2 move { get; set; }
    }
  
    public class Move2
    {
        public string name { get; set; }
        public string url { get; set; }
    }
    public class Species
    {
        public string name { get; set; }
        public string url { get; set; }
    }
    public class TypeSlot
    {
        public int slot { get; set; }

        public Type type { get; set; }

    }
    public class Sprites
    {
        public string? back_default { get; set; }
        public string? back_female { get; set; }
        public string back_shiny { get; set; }
        public string? back_shiny_female { get; set; }
        public string front_default { get; set; }
        public string? front_female { get; set; }
        public string front_shiny { get; set; }
        public string? front_shiny_female { get; set; }
        public Other other { get; set; }
    }
    public class Other
    {
        public DreamWorld dream_world { get; set; }
        public Home home { get; set; }

        [JsonProperty("official-artwork")]
        public OfficialArtwork officialartwork { get; set; }
        public Showdown showdown { get; set; }
    }
    public class DreamWorld
    {
        public string? front_default { get; set; }
        public string? front_female { get; set; }
    }
    public class OfficialArtwork
    {
        public string front_default { get; set; }
        public string front_shiny { get; set; }
    }
    public class Home
    {
        public string? front_default { get; set; }
        public string? front_female { get; set; }
        public string? front_shiny { get; set; }
        public string? front_shiny_female { get; set; }
    }
    public class Showdown
    {
        public string? back_default { get; set; }
        public string? back_female { get; set; }
        public string? back_shiny { get; set; }
        public string? back_shiny_female { get; set; }
        public string? front_default { get; set; }
        public string? front_female { get; set; }
        public string? front_shiny { get; set; }
        public string? front_shiny_female { get; set; }
    }
    public class StatSpecie
    {
        public int base_stat { get; set; } 
        public int effort { get; set; }
        public Stat stat { get; set; }
    }

}
