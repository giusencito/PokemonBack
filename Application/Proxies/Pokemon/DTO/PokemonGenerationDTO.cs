using Domain.MoveAggregate;
using Domain.SpecieAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Application.Proxies.Pokemon.DTO
{
    public record PokemonGenerationDTO
    {
        public int id { get; set; }
        public MainRegion main_region { get; set; }
        public string name { get; set; } = "";
        public List<Name> names { get; set; }

    }
    public class MainRegion
    {
        public string name { get; set; } = "";
        public string url { get; set; } = "";
    }
}
