using Domain.MoveAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Application.Proxies.Pokemon.DTO
{
    public record PokemonMoveDTO
    {
        public byte? accuracy { get; set; }
        public DamageClass damage_class { get; set; }
        public int id { get; set; }
        //public List<LearnedByPokemon> learned_by_pokemon { get; set; }
        public string name { get; set; }
        public List<Name> names { get; set; }
        public byte? power { get; set; }
        public int? pp { get; set; }
        public int priority { get; set; }
        public List<StatChange> stat_changes { get; set; }
        public Target target { get; set; }
        public Type type { get; set; }
    }
    public class Target
    {
        public string name { get; set; } = string.Empty;
        public string url { get; set; } = string.Empty;
    }
    public class Stat
    {
        public string name { get; set; } = string.Empty;
        public string url { get; set; } = string.Empty;
    }

    public class StatChange
    {
        public int change { get; set; }
        public Stat stat { get; set; }  
    }
    public class DamageClass
    {
        public string name { get; set; } = string.Empty;
        public string url { get; set; } = string.Empty;
    }
    public class Type
    {
        public string name { get; set; } = string.Empty;
        public string url { get; set; } = string.Empty;
    }
}
