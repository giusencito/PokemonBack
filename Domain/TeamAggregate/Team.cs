using Common.Core.Base;
using Domain.UserAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.TeamAggregate
{
    public class Team: EntityBase
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public bool isChosen { get; private set; }
        public string IdentityUserId { get; set; }
        public ApplicationUser ApplicationUser { get; private set; }

        public ICollection<TeamPokemon> TeamPokemons { get; private set; }


        public void SetChossen(bool option) {
           isChosen = option;
        }
        public void Rename(string name)
        {
            Name = name;
        }
        public void Delete(DateTime date)
        {
            Deleted = date;
            isChosen = false;
        }
        public static Team Create(string Name,bool isChossen,string IdentityUser) {
           var Team = new Team()
           {
               Name = Name,
               IdentityUserId = IdentityUser,
               isChosen = isChossen
           };
            return Team;
        }



    }
}
