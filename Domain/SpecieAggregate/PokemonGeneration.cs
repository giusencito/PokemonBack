using Common.Core.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Domain.SpecieAggregate
{
    public class PokemonGeneration: EntityBase
    {
        public Guid Id { get; private set; }
        public int PokemonGenerationId { get; private set; }
        public string PokemonGenerationName { get; private set; } = string.Empty;
        public string Name { get; private set; } = "";  
        public string Region { get; private set; } = string.Empty;
        public ICollection<PokemonSpecie> PokemonSpecies { get; private set; }

        public static PokemonGeneration Create(int PokemonGenerationId, string PokemonGenerationName, string Name, string Region) {
            var generation = new PokemonGeneration
            {
                PokemonGenerationId = PokemonGenerationId,
                PokemonGenerationName = PokemonGenerationName,
                Name = Name,
                Region = Region,
            };
            return generation;
        }
    }
}
