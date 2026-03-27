using Application.Proxies.Pokemon;
using Application.Repositories;
using Common.Core.Base;
using Domain.MoveAggregate;
using Domain.SpecieAggregate;
using MediatR;


namespace Application.Commands.Migration.Specie
{
    internal class SpecieMigrationCommandHandler : IRequestHandler<SpecieMigrationCommand, BaseResponseDTO>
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
        public async  Task<BaseResponseDTO> Handle(SpecieMigrationCommand request, CancellationToken cancellationToken)
        {
            BaseResponseDTO responseDTO = new BaseResponseDTO();
            List<PokemonSpecie> add = new List<PokemonSpecie>();
            using (var transaction = await _repository.BeginTransactionAsync())
            {
                for (int i = request.Skip; i <= request.Take; i++)
                {
                    var pokemon = await _pokemonProxy.GetPokemonById(i);
                    var specie = await _pokemonProxy.GetSpecie(i);
                    var hp = pokemon.stats.First(x => x.stat.name == "hp").base_stat;
                    var attack = pokemon.stats.First(x => x.stat.name == "attack").base_stat;
                    var defense = pokemon.stats.First(x => x.stat.name == "defense").base_stat;
                    var special = pokemon.stats.First(x => x.stat.name == "special-attack").base_stat;
                    var specialDefense = pokemon.stats.First(x => x.stat.name == "special-defense").base_stat;
                    var speed = pokemon.stats.First(x => x.stat.name == "speed").base_stat;
                    var generation = await _generationRepository.GetEntityAsync(x => x.PokemonGenerationName == specie.generation.name);
                    var element = PokemonSpecie.Create(pokemon.id,pokemon.name,
                        pokemon.sprites.back_default ?? "",pokemon.sprites.front_default,pokemon.sprites.other.home.front_default ?? "",
                        hp,attack, defense, special,specialDefense,speed,specie.is_baby,specie.is_legendary,specie.is_mythical,
                        generation.Id
                        );
                    add.Add(element);
                }
                await _repository.AddRangeAsync(add);
                await transaction.CommitAsync();
                responseDTO.Succeeded = true;
                responseDTO.Message = "Items creado";
                return responseDTO;
            }
        }
    }
}
