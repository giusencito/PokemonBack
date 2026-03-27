using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Proxies.Pokemon.DTO
{
    public record PokemonTypeDTO
    {
        public int id { get; set; }
        public string name { get; set; } = "";
        public List<Name> names { get; set; }
        public DamageRelations damage_relations { get; set; }
    }
    public class DamageRelation
    {
        public string name { get; set; } = "";
        public string url { get; set; } = "";
    }
    public class DamageRelations
    {
        public List<DamageRelation> double_damage_from { get; set; }
        public List<DamageRelation> double_damage_to { get; set; }
        public List<DamageRelation> half_damage_from { get; set; }
        public List<DamageRelation> half_damage_to { get; set; }
        public List<DamageRelation> no_damage_from { get; set; }
        public List<DamageRelation> no_damage_to { get; set; }
    }
}
