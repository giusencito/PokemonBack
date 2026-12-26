using Application.Queries.PokemonDetail;
using Application.Queries.PokemonMoves;


namespace Application.Queries.TeamPokemon
{
    public record TeamPokemonListDTO
    {
        public Guid SpecieId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Artwork { get; set; } = string.Empty;
        public int Order { get; set; }
        public string Front { get; set; } = string.Empty;
        public string Back { get; set; } = string.Empty;
        public int HP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int Special { get; set; }
        public int SpecialDefense { get; set; }
        public int Speed { get; set; }
        public List<PokemonDetailTypeDTO> Types { get; set; } = new List<PokemonDetailTypeDTO>();
        public List<TeamPokemonMoveDTO> Moves { get; set; } = new List<TeamPokemonMoveDTO>();
    }

    public record TeamPokemonMoveDTO : PokemonMovesDTO
    {
        public int Slot { get; set; }
    }
}
