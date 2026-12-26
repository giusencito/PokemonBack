using Common.Core.Result;
using MediatR;

namespace Application.Queries.PokemonMoves
{
    public record PokemonMovesQuery : IRequest<ResultT<IReadOnlyList<PokemonMovesDTO>>>
    {
        public PokemonMovesQuery(Guid PokemonId)
        {
            this.PokemonId = PokemonId;
        }
        public Guid PokemonId { get; set; }
    }
}
