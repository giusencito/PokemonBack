

using Common.Core.Base;
using Domain.TypeAggregate.@enum;

namespace Domain.TypeAggregate
{
    public class TypeDamage : EntityBase
    {
        public Guid PokemonTypeMainId { get; private set; }
        public Type PokemonTypeMain { get; private set; }
        public Guid PokemonTypeToId { get; private set; }
        public Type PokemonTypeTo { get; private set; }
        public Damage Damage { get; private set; }

        public static TypeDamage Create(Guid PokemonTypeMainId, Guid PokemonTypeToId, Damage Damage)
        {
            var typeDamage = new TypeDamage()
            {

                PokemonTypeMainId = PokemonTypeMainId,
                PokemonTypeToId = PokemonTypeToId,
                Damage = Damage
            };
            return typeDamage;
        }
    }
}
