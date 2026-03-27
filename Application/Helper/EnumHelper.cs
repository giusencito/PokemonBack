using Application.Repositories;
using Domain.MoveAggregate;
using Domain.MoveAggregate.@enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Helper
{
    internal class EnumHelper
    {
        public TargetDamage GetTargetDamage(string value)
        {
            switch (value) {
                case "specific-move":
                return TargetDamage.SpecificMove;
                case "selected-pokemon-me-first":
                return TargetDamage.SelectedPokemonMeFirst;
                case "ally":
                    return TargetDamage.Ally;
                case "users-field":
                    return TargetDamage.UserField;
                case "user-or-ally":
                    return TargetDamage.UserOrAlly;
                case "opponents-field":
                    return TargetDamage.OponentsField;
                case "user":
                    return TargetDamage.User;
                case "random-opponent":
                    return TargetDamage.RandomOponnent;
                case "all-other-pokemon":
                    return TargetDamage.AllOtherPokemon;
                case "selected-pokemon":
                    return TargetDamage.SelectedPokemon;
                case "all-opponents":
                    return TargetDamage.AllOponents;
                case "entire-field":
                    return TargetDamage.EntireField;
                case "user-and-allies":
                    return TargetDamage.UseAndAllies;
                case "all-pokemon":
                    return TargetDamage.AllPokemon;
                case "all-allies":
                    return TargetDamage.AllAllies;
                case "fainting-pokemon":
                    return TargetDamage.FaintingPokemon;
                default:
                    return TargetDamage.FaintingPokemon;
            }
        }
        public ClassDamage GetClassDamage(string value)
        {
            switch(value)
            {
                case "physical":
                    return ClassDamage.Physical;
                case "special":
                    return ClassDamage.Special;
                case "status":
                    return ClassDamage.Status;
                default: return ClassDamage.Status;
            }
        }
        public Stat GetStat(string value) {
            switch (value) {
                case "hp":
                    return Stat.HP;
                case "attack":
                    return Stat.ATTACK;
                case "defense":
                    return Stat.DEFENSE;
                case "special-attack":
                    return Stat.SPECIAL;
                case "special-defense":
                    return Stat.SPECIALDEFENSE;
                case "speed":
                    return Stat.SPEED;
                case "accuracy":
                    return Stat.ACCURRACY;
                case "evasion":
                    return Stat.EVASION;
                default: return Stat.EVASION;
            }
        }
    
    
    }



}
