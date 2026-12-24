using Application.Proxies.Pokemon;
using Application.Repositories;
using MediatR;
using PokemonTypeDom = Domain.TypeAggregate.PokemonType;


namespace Application.Commands.Migration.PokemonType
{
    internal class PokemonTypeMigrationRelationCommandHandler : IRequestHandler<PokemonTypeRelationMigrationCommand, MigrationResultDTO>
    {
        private readonly IPokemonSpecieRepository _repository;

        private readonly IPokemonTypeRepository  _pokemonTypeRepository;

        private readonly IPokemonProxy _pokemonProxy;

        private readonly ITypeRepository _typerepository;

        public PokemonTypeMigrationRelationCommandHandler(IPokemonSpecieRepository repository, IPokemonTypeRepository pokemonTypeRepository,
            IPokemonProxy pokemonProxy, ITypeRepository typeRepository )
        {
            _repository = repository;
            _pokemonTypeRepository = pokemonTypeRepository;
            _pokemonProxy = pokemonProxy;
            _typerepository = typeRepository;
        }

        public async Task<MigrationResultDTO> Handle(PokemonTypeRelationMigrationCommand request, CancellationToken cancellationToken)
        {
            var species = (await _repository.GetProjectedListAsync(x => x.SpecieId >= request.Skip && x.SpecieId <= request.Take,
                x => new { x.SpecieId, x.Id })).ToLookup(x => x.SpecieId, x => x.Id);
            var types = (await _typerepository.GetProjectedListAsync(x => true, x => new { x.PokemonTypeName, x.Id }))
                .ToLookup(x => x.PokemonTypeName, x => x.Id);

            return await MigrationRunner.RunAsync<List<PokemonTypeDom>>(MigrationRunner.Range(request.Skip, request.Take), async id =>
            {
                if (!species.Contains(id))
                    throw new InvalidOperationException($"Falta la especie {id}: ejecute antes RegisterSpecies");
                var specieId = species[id].First();

                var pokemon = await _pokemonProxy.GetPokemonById(id);
                var missing = pokemon.types.Select(x => x.type.name).Where(x => !types.Contains(x)).ToList();
                if (missing.Any())
                    throw new InvalidOperationException($"Faltan tipos ({string.Join(", ", missing)}): ejecute antes RegisterTypes");

                var saved = (await _pokemonTypeRepository.GetProjectedListAsync(x => x.PokemonSpecieId == specieId, x => x.TypeId)).ToHashSet();
                var add = pokemon.types.Select(x => types[x.type.name].First()).Distinct()
                    .Where(x => !saved.Contains(x))
                    .Select(x => PokemonTypeDom.Create(x, specieId))
                    .ToList();
                return add.Any() ? add : null;
            }, block => _pokemonTypeRepository.AddBlockAsync(block.SelectMany(x => x).ToList()), cancellationToken);
        }
    }
}
