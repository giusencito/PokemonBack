using Domain.MoveAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Application.Proxies.Pokemon.DTO
{
    public record PokemonTargetDamageDTO
    {
        public List<Description> descriptions { get; set; }
        public int id { get; set; }
        public string name { get; set; }
        public List<Name> names { get; set; }
    }
    public class Name
    {
        public Language language { get; set; }
        public string name { get; set; }
    }
    public class Description
    {
        public string description { get; set; }
        public Language language { get; set; }
    }

    public class Language
    {
        public string name { get; set; }
        public string url { get; set; }
    }
}
