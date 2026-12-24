using Application.Helper;
using Application.Proxies.Pokemon;
using Application.Repositories;
using Domain.MoveAggregate;
using MediatR;

namespace Application.Commands.Migration.PokemonTargetDamage
{
    internal class PokemonTargetDamageMigrationCommandHandler : IRequestHandler<PokemonTargetDamageMigrationCommand, MigrationResultDTO>
    {
        private readonly IMoveTargetRepository _repository;

        private readonly IPokemonProxy _pokemonProxy;

        private readonly IPokemonListProxy _pokemonListProxy;

        private readonly EnumHelper enumHelper = new();
        public PokemonTargetDamageMigrationCommandHandler(IMoveTargetRepository repository, IPokemonProxy pokemonProxy, IPokemonListProxy pokemonListProxy)
        {
            _repository = repository;
            _pokemonProxy = pokemonProxy;
            _pokemonListProxy = pokemonListProxy;
        }
        public async Task<MigrationResultDTO> Handle(PokemonTargetDamageMigrationCommand request, CancellationToken cancellationToken)
        {
            var list = await _pokemonListProxy.GetMoveTargets();
            var existing = (await _repository.GetProjectedListAsync(x => true, x => x.PokemonMoveTargetId)).ToHashSet();

            return await MigrationRunner.RunAsync<MoveTarget>(list.GetNormalIds(), async id =>
            {
                if (existing.Contains(id))
                    return null;
                var moveTarget = await _pokemonProxy.GetMoveTarget(id);
                var description = moveTarget.descriptions.FirstOrDefault(x => x.language.name == "en")?.description ?? "Sin Descripción";
                return MoveTarget.Create(moveTarget.id, moveTarget.name, description, enumHelper.GetTargetDamage(moveTarget.name));
            }, _repository.AddBlockAsync, cancellationToken);
        }
    }
}
