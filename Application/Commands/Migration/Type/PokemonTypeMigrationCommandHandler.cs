using Application.Proxies.Pokemon;
using Application.Repositories;
using MediatR;
using TypeDom = Domain.TypeAggregate.Type;


namespace Application.Commands.Migration.Type
{
    internal class PokemonTypeMigrationCommandHandler : IRequestHandler<PokemonTypeMigrationCommand, MigrationResultDTO>
    {
        private readonly ITypeRepository _repository;

        private readonly IPokemonProxy _pokemonProxy;

        private readonly IPokemonListProxy _pokemonListProxy;
        public PokemonTypeMigrationCommandHandler(ITypeRepository repository, IPokemonProxy pokemonProxy, IPokemonListProxy pokemonListProxy)
        {
            _repository = repository;
            _pokemonProxy = pokemonProxy;
            _pokemonListProxy = pokemonListProxy;
        }
        public async Task<MigrationResultDTO> Handle(PokemonTypeMigrationCommand request, CancellationToken cancellationToken)
        {
            var list = await _pokemonListProxy.GetTypes();
            var existing = (await _repository.GetProjectedListAsync(x => true, x => x.PokemonTypeId)).ToHashSet();

            return await MigrationRunner.RunAsync<TypeDom>(list.GetNormalIds(), async id =>
            {
                if (existing.Contains(id))
                    return null;
                var type = await _pokemonProxy.GetType(id);
                var selected = type.names.FirstOrDefault(x => x.language.name == "es")
                    ?? type.names.FirstOrDefault(x => x.language.name == "en");
                return TypeDom.Create(type.id, type.name, selected?.name ?? type.name);
            }, _repository.AddBlockAsync, cancellationToken);
        }
    }
}
