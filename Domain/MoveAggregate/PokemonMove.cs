using Common.Core.Base;
using Domain.SpecieAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.MoveAggregate
{
    public class PokemonMove : EntityBase
    {
        public Guid MoveId { get; private set; }
        public Move Move { get; private set; }

        public Guid PokemonSpecieId { get; private set; }

        public PokemonSpecie PokemonSpecie { get; private set; }

        public static PokemonMove Create(Guid MoveId, Guid PokemonSpecieId)
        {
            var pokemon_move = new PokemonMove(){ 
                MoveId = MoveId,
                PokemonSpecieId = PokemonSpecieId
            };
            return pokemon_move;
        }
    }
}
