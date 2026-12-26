using Application.Queries.PokemonDetail;

namespace Application.Queries.PokemonMoves
{
    public record PokemonMovesDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public PokemonDetailTypeDTO Type { get; set; } = new PokemonDetailTypeDTO();
        /// <summary>Physical, Special o Status</summary>
        public string ClassDamage { get; set; } = string.Empty;
        public int? Power { get; set; }
        public int? Accuracy { get; set; }
        public int PP { get; set; }
        public int Priority { get; set; }
    }
}
