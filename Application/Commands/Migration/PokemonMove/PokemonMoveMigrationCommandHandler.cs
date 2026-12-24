using Application.Proxies.Pokemon;
using Application.Repositories;
using MediatR;
using PokemonMoveDom = Domain.MoveAggregate.PokemonMove;


namespace Application.Commands.Migration.PokemonMove
{
    internal class PokemonMoveMigrationCommandHandler : IRequestHandler<PokemonMoveMigrationCommand, MigrationResultDTO>
    {
        private readonly IPokemonSpecieRepository _repository;

        private readonly IPokemonMoveRepository _pokemonMoveRepository;

        private readonly IPokemonProxy _pokemonProxy;

        private readonly IMoveRepository _moverepository;

        public PokemonMoveMigrationCommandHandler(IPokemonSpecieRepository repository,
            IPokemonMoveRepository pokemonMoveRepository,
            IPokemonProxy pokemonProxy, IMoveRepository moveRepository)
        {
            _repository = repository;
            _pokemonMoveRepository = pokemonMoveRepository;
            _pokemonProxy = pokemonProxy;
            _moverepository = moveRepository;
        }
        public async Task<MigrationResultDTO> Handle(PokemonMoveMigrationCommand request, CancellationToken cancellationToken)
        {
            var species = (await _repository.GetProjectedListAsync(x => x.SpecieId >= request.Skip && x.SpecieId <= request.Take,
                x => new { x.SpecieId, x.Id })).ToLookup(x => x.SpecieId, x => x.Id);
            var moves = (await _moverepository.GetProjectedListAsync(x => true, x => new { x.PokemonMoveName, x.Id }))
                .ToLookup(x => x.PokemonMoveName, x => x.Id);

            return await MigrationRunner.RunAsync<List<PokemonMoveDom>>(MigrationRunner.Range(request.Skip, request.Take), async id =>
            {
                if (!species.Contains(id))
                    throw new InvalidOperationException($"Falta la especie {id}: ejecute antes RegisterSpecies");
                var specieId = species[id].First();

                var pokemon = await _pokemonProxy.GetPokemonById(id);
                var missing = pokemon.moves.Select(x => x.move.name).Where(x => !moves.Contains(x)).ToList();
                if (missing.Any())
                    throw new InvalidOperationException($"Faltan {missing.Count} movimientos ({string.Join(", ", missing.Take(5))}): ejecute antes RegisterMoves");

                var saved = (await _pokemonMoveRepository.GetProjectedListAsync(x => x.PokemonSpecieId == specieId, x => x.MoveId)).ToHashSet();
                var add = pokemon.moves.Select(x => moves[x.move.name].First()).Distinct()
                    .Where(x => !saved.Contains(x))
                    .Select(x => PokemonMoveDom.Create(x, specieId))
                    .ToList();
                return add.Any() ? add : null;
            }, block => _pokemonMoveRepository.AddBlockAsync(block.SelectMany(x => x).ToList()), cancellationToken);
        }
    }
}
