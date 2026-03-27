using Common.Core.Base;
using Domain.MoveAggregate;
using Domain.SpecieAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.TypeAggregate
{
    public class Type: EntityBase
    {
        public Guid Id { get; private set; }
        public int PokemonTypeId { get; private set; }
        public string PokemonTypeName { get; private set; } = string.Empty;
        public string Name { get; private set; } = "";
        public string? Color { get; private set; } = "";
        public ICollection<TypeDamage> PokemonTypeMains { get; private set; }
        public ICollection<TypeDamage> PokemonTypeTos { get; private set; }
        public ICollection<Move> Moves { get; private set; }

        public static Type Create(int PokemonTypeId, string PokemonTypeName, string Name)
        {
            var type = new Type
            {
                PokemonTypeId = PokemonTypeId,
                PokemonTypeName = PokemonTypeName,
                Name = Name,
            };
            return type;
        }
    }
}
