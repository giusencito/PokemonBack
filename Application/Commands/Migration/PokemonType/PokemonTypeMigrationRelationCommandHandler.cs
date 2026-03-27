using Application.Proxies.Pokemon;
using Application.Repositories;
using Common.Core.Base;
using Domain.SpecieAggregate;
using MediatR;
using PokemonTypeDom = Domain.TypeAggregate.PokemonType;


namespace Application.Commands.Migration.PokemonType
{
    internal class PokemonTypeMigrationRelationCommandHandler : IRequestHandler<PokemonTypeRelationMigrationCommand, BaseResponseDTO>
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

        public async Task<BaseResponseDTO> Handle(PokemonTypeRelationMigrationCommand request, CancellationToken cancellationToken)
        {
            BaseResponseDTO responseDTO = new BaseResponseDTO();
            List<PokemonTypeDom> add = new List<PokemonTypeDom>();
            using (var transaction = await _repository.BeginTransactionAsync())
            {
                for (int i = request.Skip; i <= request.Take; i++)
                {
                    var pokemon = await _pokemonProxy.GetPokemonById(i);
                    var specie = await _repository.GetEntityAsync(x => x.SpecieId == pokemon.id);
                    foreach (var item in pokemon.types)
                    {
                        var type = await _typerepository.GetEntityAsync(x => x.PokemonTypeName == item.type.name);
                        var element = PokemonTypeDom.Create(type.Id,specie.Id
                        );
                        add.Add(element);
                    }  
                }
                await _pokemonTypeRepository.AddRangeAsync(add);
                await transaction.CommitAsync();
                responseDTO.Succeeded = true;
                responseDTO.Message = "Items creado";
                return responseDTO;
            }
        }
    }
}
