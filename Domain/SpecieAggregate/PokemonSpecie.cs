using Common.Core.Base;
using Domain.MoveAggregate;
using Domain.TeamAggregate;
using Domain.TypeAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Domain.SpecieAggregate
{
    public class PokemonSpecie: EntityBase
    {
        public Guid Id { get; private set; }
        public int SpecieId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Back { get; private set; } = string.Empty;
        public string Front { get; private set; } = string.Empty;
        public string Artwork { get; private set; } = string.Empty;
        public int HP { get; private set; }
        public int Attack { get; private set; }
        public int Special { get; private set; }
        public int Defense { get; private set; }
        public int SpecialDefense { get; private set; }
        public int Speed { get; private set; }
        public bool isBaby { get; private set; }
        public bool isLegendary { get; private set; }
        public bool isMythical { get; private set; }
        public Guid? PreviousPokemonId { get; private set; }
        public PokemonSpecie? PreviousPokemon { get; private set; }
        public Guid? NextPokemonId { get; private set; }
        public PokemonSpecie? NextPokemon { get; private set; }
        public Guid PokemonGenerationId { get; private set; }
        public PokemonGeneration PokemonGeneration { get; private set; }
        public ICollection<PokemonType> PokemonTypes { get; private set; }
        public ICollection<PokemonSpecie> PreviousPokemons { get; private set; }
        public ICollection<PokemonSpecie> NextPokemons { get; private set; } 
        public ICollection<PokemonMove> PokemonMoves { get; private set; }
        public ICollection<TeamPokemon> TeamPokemons { get; private set; }



        public static PokemonSpecie Create(int SpecieId,string Name, string Back,
            string Front, string Artwork, int HP, int Attack, int Special, int Defense, 
            int SpecialDefense, int Speed, bool isBaby, bool isLegendary, bool isMythical,
            Guid PokemonGenerationId
            )
        { 
            var specie = new PokemonSpecie()
            {
                Special = Special,
                Defense = Defense,
                SpecialDefense = SpecialDefense,
                SpecieId= SpecieId,
                Name = Name,
                Back = Back,
                Front = Front,
                Artwork = Artwork,
                HP = HP, Attack = Attack,
                Speed = Speed,
                isBaby = isBaby,
                isLegendary = isLegendary,
                isMythical = isMythical,
                PokemonGenerationId = PokemonGenerationId
            };
            return specie;
        }

    }
}
