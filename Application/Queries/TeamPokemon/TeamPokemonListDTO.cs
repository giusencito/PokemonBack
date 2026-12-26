using Application.Queries.PokemonDetail;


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
    }
    public record PokemonDetailTypeDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
    }



}
