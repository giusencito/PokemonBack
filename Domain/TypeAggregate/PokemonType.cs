using Common.Core.Base;
using Domain.MoveAggregate;
using Domain.SpecieAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Domain.TypeAggregate
{
    public class PokemonType : EntityBase
    {
        public Guid TypeId { get; private set; }
        public Type Type { get; private set; }

        public Guid PokemonSpecieId { get; private set; }
        public PokemonSpecie PokemonSpecie { get; private set; }


        public static PokemonType Create (Guid TypeId, Guid PokemonSpecieId)
        {
            var type = new PokemonType()
            {
                TypeId = TypeId,
                PokemonSpecieId = PokemonSpecieId
            };
            return type;
        }


    }
}
