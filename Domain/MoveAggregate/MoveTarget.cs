using Common.Core.Base;
using Domain.MoveAggregate.@enum;
using Domain.SpecieAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.MoveAggregate
{
    public class MoveTarget: EntityBase
    {
        public Guid Id { get; private set; }

        public int PokemonMoveTargetId { get; private set; }

        public string Name { get; private set; } = "";

        public string Description { get; private set; } = "";

        public TargetDamage TargetDamage { get; private set; }

        public ICollection<Move> Moves { get; private set; }

        public static MoveTarget Create(int PokemonMoveTargetId, string Name, string Description, TargetDamage TargetDamage)
        {
            var target = new MoveTarget
            {
                PokemonMoveTargetId = PokemonMoveTargetId,
                Description = Description,
                Name = Name,
                TargetDamage = TargetDamage,
            };
            return target;
        }

    }
}
