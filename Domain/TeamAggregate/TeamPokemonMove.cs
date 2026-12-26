using Common.Core.Base;
using Domain.MoveAggregate;

namespace Domain.TeamAggregate
{
    public class TeamPokemonMove : EntityBase
    {
        public Guid TeamId { get; private set; }
        // Posición del Pokémon en el equipo (1 a 6)
        public byte Order { get; private set; }
        public TeamPokemon TeamPokemon { get; private set; }
        // Posición del movimiento en el Pokémon (1 a 4)
        public Guid MoveId { get; private set; }
        public Move Move { get; private set; }
        public byte Slot { get; private set; }


        public static TeamPokemonMove Create(Guid TeamId, byte Order, byte Slot, Guid MoveId)
        {
            return new TeamPokemonMove()
            {
                TeamId = TeamId,
                Order = Order,
                Slot = Slot,
                MoveId = MoveId
            };
        }
    }
}
