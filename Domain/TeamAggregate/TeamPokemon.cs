using Common.Core.Base;
using Domain.SpecieAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.TeamAggregate
{
    public class TeamPokemon : EntityBase
    {
        public Guid PokemonSpecieId { get; private set; }
        public PokemonSpecie PokemonSpecie { get; private set; }
        public Guid TeamId { get; private set; }
        public Team Team { get; private set; }
        public byte Order { get; private set; }
        public ICollection<TeamPokemonMove> Moves { get; private set; }

        public void setPokemonSpecieId(Guid pokemonSpecieId)
        {
            this.PokemonSpecieId = pokemonSpecieId;
        }

        public static TeamPokemon Create(Guid PokemonSpecieId, Guid TeamId, byte Order)
        {
            var teamPokemon = new TeamPokemon()
            {
                PokemonSpecieId = PokemonSpecieId,
                TeamId = TeamId,
                Order = Order
            };
            return teamPokemon;
        }

    }
}
