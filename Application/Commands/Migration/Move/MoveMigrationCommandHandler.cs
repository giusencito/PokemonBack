using Application.Helper;
using Application.Proxies.Pokemon;
using Application.Repositories;
using Domain.MoveAggregate;
using MediatR;
using MoveDom = Domain.MoveAggregate.Move;

namespace Application.Commands.Migration.Move
{
    internal class MoveMigrationCommandHandler : IRequestHandler<MoveMigrationCommand, MigrationResultDTO>
    {
        private readonly IMoveRepository _repository;

        private readonly IPokemonProxy _pokemonProxy;

        private readonly IMoveTargetRepository _movetargetRepository;

        private readonly ITypeRepository _typeRepository;

        private readonly IStatChangeRepository _statChangeRepository;

        private readonly EnumHelper enumHelper = new();

        private record MoveWithStats(MoveDom Move, List<StatChange> Stats);

        public MoveMigrationCommandHandler(IMoveRepository moveRepository, IPokemonProxy pokemonProxy,
            IMoveTargetRepository movetargetRepository, ITypeRepository typeRepository, IStatChangeRepository statChangeRepository)
        {
            _repository = moveRepository;
            _pokemonProxy = pokemonProxy;
            _movetargetRepository = movetargetRepository;
            _typeRepository = typeRepository;
            _statChangeRepository = statChangeRepository;
        }

        public async Task<MigrationResultDTO> Handle(MoveMigrationCommand request, CancellationToken cancellationToken)
        {
            var existing = (await _repository.GetProjectedListAsync(x => true, x => x.PokemonMoveId)).ToHashSet();
            var targets = (await _movetargetRepository.GetProjectedListAsync(x => true, x => new { x.Name, x.Id })).ToLookup(x => x.Name, x => x.Id);
            var types = (await _typeRepository.GetProjectedListAsync(x => true, x => new { x.PokemonTypeName, x.Id })).ToLookup(x => x.PokemonTypeName, x => x.Id);

            return await MigrationRunner.RunAsync<MoveWithStats>(MigrationRunner.Range(request.Skip, request.Take), async id =>
            {
                if (existing.Contains(id))
                    return null;

                var move = await _pokemonProxy.GetMoveBy(id);
                if (move.pp == null)
                    throw new InvalidOperationException($"El movimiento '{move.name}' no tiene PP en PokeAPI (movimiento especial)");
                if (!targets.Contains(move.target.name))
                    throw new InvalidOperationException($"Falta el objetivo '{move.target.name}': ejecute antes RegisterMoveTargets");
                if (!types.Contains(move.type.name))
                    throw new InvalidOperationException($"Falta el tipo '{move.type.name}': ejecute antes RegisterTypes");

                var selected = move.names.FirstOrDefault(x => x.language.name == "es")
                    ?? move.names.FirstOrDefault(x => x.language.name == "en")
                    ?? move.names.FirstOrDefault();
                Guid newId = Guid.NewGuid();
                var newMove = MoveDom.Create(newId, move.id, move.name, selected?.name ?? move.name,
                    move.accuracy, move.power, Convert.ToByte(move.pp.Value), move.priority,
                    enumHelper.GetClassDamage(move.damage_class.name),
                    targets[move.target.name].First(), types[move.type.name].First());
                var stats = move.stat_changes
                    .Select(x => StatChange.Create(x.change, enumHelper.GetStat(x.stat.name), newId))
                    .ToList();
                return new MoveWithStats(newMove, stats);
            }, SaveAsync, cancellationToken);
        }

        private async Task SaveAsync(List<MoveWithStats> block)
        {
            // Un movimiento y sus cambios de stats se guardan juntos o no se guardan.
            using var transaction = await _repository.BeginTransactionAsync();
            await _repository.AddBlockAsync(block.Select(x => x.Move).ToList());
            await _statChangeRepository.AddBlockAsync(block.SelectMany(x => x.Stats).ToList());
            await transaction.CommitAsync();
        }
    }
}
