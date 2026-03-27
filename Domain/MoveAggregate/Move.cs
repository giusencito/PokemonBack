using Common.Core.Base;
using Domain.MoveAggregate.@enum;
using Domain.TypeAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.MoveAggregate
{
    public class Move: EntityBase
    {
        public Guid Id { get; private set; }
        public int PokemonMoveId { get; private set; }
        public string PokemonMoveName { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public byte? Accuracy { get; private set; }
        public byte? Power { get; private set; }
        public byte PP { get; private set; }
        public int Priority { get; private set; }
        public ClassDamage ClassDamage { get; private set; }
        public Guid MoveTargetId {  get; private set; }
        public MoveTarget MoveTarget { get; private set; }
        public Guid TypeId { get; private set; }
        public TypeAggregate.Type Type { get; private set; }
        public ICollection<PokemonMove> PokemonMoves { get; private set; }
        public ICollection<StatChange> StatChanges { get; private set; }


        public static Move Create(Guid Id, int PokemonMoveId, string PokemonMoveName,string Name ,byte? Accuracy, byte? Power,
            byte PP, int Priority, ClassDamage ClassDamage, Guid MoveTargetId, Guid TypeId)
        {
            var move = new Move() {
                Id = Id,
                PokemonMoveId = PokemonMoveId,
                Accuracy = Accuracy,
                PokemonMoveName = PokemonMoveName,
                Name = Name,
                Power = Power,
                PP = PP,
                Priority = Priority,
                ClassDamage = ClassDamage,
                MoveTargetId = MoveTargetId,
                TypeId = TypeId
            };
            return move;
        }



    }
}
