using Common.Core.Result;
using MediatR;

namespace Application.Queries.PokemonEffectiveness
{
    public record PokemonEffectivenessQuery : IRequest<ResultT<PokemonEffectivenessDTO>>
    {
        public PokemonEffectivenessQuery(Guid PokemonId)
        {
            this.PokemonId = PokemonId;
        }
        public Guid PokemonId { get; set; }
    }
}
