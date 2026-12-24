using Application.Proxies.Pokemon;
using Application.Repositories;
using Domain.SpecieAggregate;
using MediatR;


namespace Application.Commands.Migration.Specie
{
    internal class SpecieMigrationCommandHandler : IRequestHandler<SpecieMigrationCommand, MigrationResultDTO>
    {
        private readonly IPokemonSpecieRepository _repository;

        private readonly IPokemonProxy _pokemonProxy;

        private readonly IPokemonGenerationRepository _generationRepository;

        public SpecieMigrationCommandHandler(IPokemonSpecieRepository repository, IPokemonProxy pokemonProxy,
            IPokemonGenerationRepository pokemonGenerationRepository) {

            _repository = repository;
            _pokemonProxy = pokemonProxy;
            _generationRepository = pokemonGenerationRepository;
        }
        public async Task<MigrationResultDTO> Handle(SpecieMigrationCommand request, CancellationToken cancellationToken)
        {
            var existing = (await _repository.GetProjectedListAsync(x => true, x => x.SpecieId)).ToHashSet();
            var generations = (await _generationRepository.GetProjectedListAsync(x => true, x => new { x.PokemonGenerationName, x.Id }))
                .ToLookup(x => x.PokemonGenerationName, x => x.Id);

            return await MigrationRunner.RunAsync<PokemonSpecie>(MigrationRunner.Range(request.Skip, request.Take), async id =>
            {
                if (existing.Contains(id))
                    return null;

                var pokemon = await _pokemonProxy.GetPokemonById(id);
                var specie = await _pokemonProxy.GetSpecie(id);
                if (!generations.Contains(specie.generation.name))
                    throw new InvalidOperationException($"Falta la generación '{specie.generation.name}': ejecute antes RegisterGenerations");

                int BaseStat(string name) => pokemon.stats.First(x => x.stat.name == name).base_stat;

                // Argumentos con nombre: son varios enteros seguidos y es fácil intercambiarlos.
                return PokemonSpecie.Create(
                    SpecieId: pokemon.id,
                    Name: pokemon.name,
                    Back: pokemon.sprites.back_default ?? "",
                    Front: pokemon.sprites.front_default ?? "",
                    Artwork: pokemon.sprites.other?.home?.front_default ?? "",
                    HP: BaseStat("hp"),
                    Attack: BaseStat("attack"),
                    Special: BaseStat("special-attack"),
                    Defense: BaseStat("defense"),
                    SpecialDefense: BaseStat("special-defense"),
                    Speed: BaseStat("speed"),
                    isBaby: specie.is_baby,
                    isLegendary: specie.is_legendary,
                    isMythical: specie.is_mythical,
                    PokemonGenerationId: generations[specie.generation.name].First());
            }, _repository.AddBlockAsync, cancellationToken);
        }
    }
}
