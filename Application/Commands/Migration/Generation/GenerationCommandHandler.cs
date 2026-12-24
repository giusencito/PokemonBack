using Application.Proxies.Pokemon;
using Application.Repositories;
using Domain.SpecieAggregate;
using MediatR;

namespace Application.Commands.Migration.Generation
{
    internal class GenerationCommandHandler : IRequestHandler<GenerationCommand, MigrationResultDTO>
    {
        private readonly IPokemonGenerationRepository _repository;

        private readonly IPokemonProxy _pokemonProxy;

        private readonly IPokemonListProxy _pokemonListProxy;
        public GenerationCommandHandler(IPokemonGenerationRepository repository, IPokemonProxy pokemonProxy, IPokemonListProxy pokemonListProxy)
        {
            _repository = repository;
            _pokemonProxy = pokemonProxy;
            _pokemonListProxy = pokemonListProxy;
        }

        public async Task<MigrationResultDTO> Handle(GenerationCommand request, CancellationToken cancellationToken)
        {
            var list = await _pokemonListProxy.GetGenerations();
            var existing = (await _repository.GetProjectedListAsync(x => true, x => x.PokemonGenerationId)).ToHashSet();

            return await MigrationRunner.RunAsync<PokemonGeneration>(list.GetNormalIds(), async id =>
            {
                if (existing.Contains(id))
                    return null;
                var generation = await _pokemonProxy.GetGeneration(id);
                var name = generation.names.FirstOrDefault(x => x.language.name == "es")?.name ?? generation.name;
                return PokemonGeneration.Create(generation.id, generation.name, name, generation.main_region.name);
            }, _repository.AddBlockAsync, cancellationToken);
        }
    }
}
