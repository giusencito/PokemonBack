using Application.Proxies.Pokemon;
using Application.Proxies.Pokemon.DTO;
using Application.Repositories;
using Common.Core.Base;
using MediatR;
using PokemonMoveDom = Domain.MoveAggregate.PokemonMove;


namespace Application.Commands.Migration.PokemonMove
{
    internal class PokemonMoveMigrationCommandHandler : IRequestHandler<PokemonMoveMigrationCommand, BaseResponseDTO>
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
        public async Task<BaseResponseDTO> Handle(PokemonMoveMigrationCommand request, CancellationToken cancellationToken)
        {
            BaseResponseDTO responseDTO = new BaseResponseDTO();
            List<PokemonMoveDom> add = new List<PokemonMoveDom>();
            using (var transaction = await _repository.BeginTransactionAsync())
            {
                for (int i = request.Skip; i <= request.Take; i++)
                {
                    var pokemon = await _pokemonProxy.GetPokemonById(i);
                    var specie = await _repository.GetEntityAsync(x => x.SpecieId == pokemon.id);
                    foreach (var item in pokemon.moves)
                    {
                        var move = await _moverepository.GetEntityAsync(x => x.PokemonMoveName == item.move.name);
                        var element = PokemonMoveDom.Create(move.Id, specie.Id
                        );
                        add.Add(element);
                    }
                }
                await _pokemonMoveRepository.AddRangeAsync(add);
                await transaction.CommitAsync();
                responseDTO.Succeeded = true;
                responseDTO.Message = "Items creado";
                return responseDTO;
            }
        }
    }
}
