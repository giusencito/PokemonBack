using Application.Queries.PokemonDetail;
using Application.Repositories;
using Common.Core.Result;
using MediatR;

namespace Application.Queries.PokemonMoves
{
    internal class PokemonMovesQueryHandler : IRequestHandler<PokemonMovesQuery, ResultT<IReadOnlyList<PokemonMovesDTO>>>
    {
        private readonly IPokemonSpecieRepository pokemonSpecieRepository;

        private readonly IPokemonMoveRepository pokemonMoveRepository;

        public PokemonMovesQueryHandler(IPokemonSpecieRepository pokemonSpecieRepository, IPokemonMoveRepository pokemonMoveRepository)
        {
            this.pokemonSpecieRepository = pokemonSpecieRepository;
            this.pokemonMoveRepository = pokemonMoveRepository;
        }

        public async Task<ResultT<IReadOnlyList<PokemonMovesDTO>>> Handle(PokemonMovesQuery request, CancellationToken cancellationToken)
        {
            var exists = await pokemonSpecieRepository.GetBooleanAsync(x => x.Id == request.PokemonId && x.Deleted == null);
            if (!exists)
                return ResultT<IReadOnlyList<PokemonMovesDTO>>.Failure(
                    ConfigurationErrors.NotFound(request.PokemonId));

            var moves = await pokemonMoveRepository.GetProjectedListAsync(
                predicate: x => x.PokemonSpecieId == request.PokemonId && x.Deleted == null && x.Move.Deleted == null,
                selector: x => new PokemonMovesDTO
                {
                    Id = x.MoveId,
                    Name = x.Move.Name,
                    Type = new PokemonDetailTypeDTO { Id = x.Move.TypeId, Name = x.Move.Type.Name },
                    ClassDamage = x.Move.ClassDamage.ToString(),
                    Power = x.Move.Power,
                    Accuracy = x.Move.Accuracy,
                    PP = x.Move.PP,
                    Priority = x.Move.Priority
                },
                orderBy: query => query.OrderBy(x => x.Move.Name));
            return ResultT<IReadOnlyList<PokemonMovesDTO>>.Success(moves);
        }
    }
}
