using Application.Helper;
using Application.Proxies.Pokemon;
using Application.Proxies.Pokemon.DTO;
using Application.Repositories;
using Common.Core.Base;
using Domain.MoveAggregate;
using MediatR;
using TypeDom = Domain.TypeAggregate.Type;


namespace Application.Commands.Migration.Type
{
    internal class PokemonTypeMigrationCommandHandler : IRequestHandler<PokemonTypeMigrationCommand, BaseResponseDTO>
    {
        private readonly ITypeRepository _repository;

        private readonly IPokemonProxy _pokemonProxy;

        private readonly IPokemonListProxy _pokemonListProxy;
        public PokemonTypeMigrationCommandHandler(ITypeRepository repository, IPokemonProxy pokemonProxy, IPokemonListProxy pokemonListProxy = null)
        {
            _repository = repository;
            _pokemonProxy = pokemonProxy;
            _pokemonListProxy = pokemonListProxy;
        }
        public async Task<BaseResponseDTO> Handle(PokemonTypeMigrationCommand request, CancellationToken cancellationToken)
        {
            BaseResponseDTO responseDTO = new BaseResponseDTO();
            var list = await _pokemonListProxy.GetTypes();
            List<TypeDom> add = new List<TypeDom>();
            using (var transaction = await _repository.BeginTransactionAsync())
            {
                for (int i = 1; i <= list.results.Count - 1; i++)
                {
                    var type = await _pokemonProxy.GetType(i);
                    var names = type.names.Where(x => x.language.name == "es" || x.language.name == "en").ToList();
                    var selected = names.First(x=> x.language.name == "es") ?? names.First(x => x.language.name == "en");
                    var newType = TypeDom.Create(type.id,type.name, selected.name
                        );
                    add.Add(newType);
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
