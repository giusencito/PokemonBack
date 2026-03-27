using Common.Core.Result;
using MediatR;


namespace Application.Queries.PokemonDetail
{
    public record PokemonDetailQuery: IRequest<ResultT<PokemonDetailDTO>>
    {
        public PokemonDetailQuery(Guid PokemonId)
        {
            this.PokemonId = PokemonId;
        }
        public Guid PokemonId { get; set; }
    }
    
}
