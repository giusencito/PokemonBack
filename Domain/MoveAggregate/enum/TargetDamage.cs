using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.MoveAggregate.@enum
{
    public enum TargetDamage
    {
        SpecificMove,SelectedPokemonMeFirst,Ally,
        UserField,UserOrAlly,OponentsField,User,RandomOponnent,
        AllOtherPokemon,SelectedPokemon,AllOponents,EntireField,
        UseAndAllies,AllPokemon,AllAllies,FaintingPokemon
    }
}
