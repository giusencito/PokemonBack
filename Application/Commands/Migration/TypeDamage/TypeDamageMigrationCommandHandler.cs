using Application.Proxies.Pokemon;
using Application.Proxies.Pokemon.DTO;
using Application.Repositories;
using Common.Core.Base;
using Domain.TypeAggregate.@enum;
using MediatR;
using TypeDamageDom = Domain.TypeAggregate.TypeDamage;


namespace Application.Commands.Migration.TypeDamage
{
    internal class TypeDamageMigrationCommandHandler : IRequestHandler<TypeDamageMigrationCommand, BaseResponseDTO>
    {
        private readonly ITypeRepository _repository;

        private readonly IPokemonProxy _pokemonProxy;

        private readonly IPokemonListProxy _pokemonListProxy;

        private readonly ITypeDamageRepository _typeDamageRepository;
        public TypeDamageMigrationCommandHandler(ITypeRepository repository, IPokemonProxy pokemonProxy, 
            IPokemonListProxy pokemonListProxy,ITypeDamageRepository typeDamageRepository)
        {
            _repository = repository;
            _pokemonProxy = pokemonProxy;
            _pokemonListProxy = pokemonListProxy;
            _typeDamageRepository = typeDamageRepository;
        }
        private async Task<TypeDamageDom> CreateNewDamage(DamageRelation damageRelation,Damage damage, ITypeRepository _repository,Guid Id) {
            var typeTO = await _repository.GetEntityAsync(x => x.PokemonTypeName == damageRelation.name);
            var newTypeDamage = TypeDamageDom.Create(Id, typeTO.Id, damage
           );
            return newTypeDamage;
        }
        public async Task<BaseResponseDTO> Handle(TypeDamageMigrationCommand request, CancellationToken cancellationToken)
        {
            BaseResponseDTO responseDTO = new BaseResponseDTO();
            var list = await _pokemonListProxy.GetTypes();
            List<TypeDamageDom> add = new List<TypeDamageDom>();
            using (var transaction = await _repository.BeginTransactionAsync())
            {
                for (int i = 1; i <= list.results.Count - 1; i++)
                {
                    var typeProxy = await _pokemonProxy.GetType(i);
                    var relations = typeProxy.damage_relations;
                    var type = await _repository.GetEntityAsync(x => x.PokemonTypeId == typeProxy.id);
                    foreach (var item in relations.half_damage_to)
                    {
                        var creation = await CreateNewDamage(item, Damage.HalfDamageTo, _repository, type.Id);
                        add.Add(creation);
                    }
                    foreach (var item in relations.double_damage_to)
                    {
                        var creation = await CreateNewDamage(item, Damage.DoubleDamageTo, _repository, type.Id);
                        add.Add(creation);
                    }
                    foreach (var item in relations.double_damage_from)
                    {
                        var creation = await CreateNewDamage(item, Damage.DoubleDamageFrom, _repository, type.Id);
                        add.Add(creation);
                    }
                    foreach (var item in relations.half_damage_from)
                    {
                        var creation = await CreateNewDamage(item, Damage.HalfDamageFrom, _repository, type.Id);
                        add.Add(creation);
                    }
                    foreach (var item in relations.no_damage_from)
                    {
                        var creation = await CreateNewDamage(item, Damage.NoDamageFrom, _repository, type.Id);
                        add.Add(creation);
                    }
                    foreach (var item in relations.no_damage_to)
                    {
                        var creation = await CreateNewDamage(item, Damage.NoDamageTo, _repository, type.Id);
                        add.Add(creation);
                    }
                }
                await _typeDamageRepository.AddRangeAsync(add);
                await transaction.CommitAsync();
                responseDTO.Succeeded = true;
                responseDTO.Message = "Items creado";
                return responseDTO;
            }
        }
    }
}
