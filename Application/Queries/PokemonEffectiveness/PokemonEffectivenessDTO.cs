using Application.Queries.PokemonDetail;

namespace Application.Queries.PokemonEffectiveness
{
    public record PokemonEffectivenessDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<PokemonDetailTypeDTO> Types { get; set; } = new List<PokemonDetailTypeDTO>();
        /// <summary>Tipos que le hacen más daño (x2 o x4)</summary>
        public List<TypeMultiplierDTO> Weaknesses { get; set; } = new List<TypeMultiplierDTO>();
        /// <summary>Tipos que le hacen menos daño (x0.5 o x0.25)</summary>
        public List<TypeMultiplierDTO> Resistances { get; set; } = new List<TypeMultiplierDTO>();
        /// <summary>Tipos que no le hacen daño (x0)</summary>
        public List<TypeMultiplierDTO> Immunities { get; set; } = new List<TypeMultiplierDTO>();
        /// <summary>Tipos a los que hace x2 atacando con alguno de sus propios tipos</summary>
        public List<TypeMultiplierDTO> Strengths { get; set; } = new List<TypeMultiplierDTO>();
    }

    public record TypeMultiplierDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Multiplier { get; set; }
    }
}
