using Application.Proxies.Pokemon;
using Application.Proxies.Pokemon.DTO;
using Application.Repositories;
using Domain.TypeAggregate.@enum;
using MediatR;
using TypeDamageDom = Domain.TypeAggregate.TypeDamage;


namespace Application.Commands.Migration.TypeDamage
{
    internal class TypeDamageMigrationCommandHandler : IRequestHandler<TypeDamageMigrationCommand, MigrationResultDTO>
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

        public async Task<MigrationResultDTO> Handle(TypeDamageMigrationCommand request, CancellationToken cancellationToken)
        {
            var list = await _pokemonListProxy.GetTypes();
            var types = (await _repository.GetProjectedListAsync(x => true, x => new { x.PokemonTypeName, x.Id }))
                .ToLookup(x => x.PokemonTypeName, x => x.Id);
            var existing = (await _typeDamageRepository.GetProjectedListAsync(x => true,
                x => new { x.PokemonTypeMainId, x.PokemonTypeToId, x.Damage })).ToHashSet();

            Guid FindType(string name) => types.Contains(name)
                ? types[name].First()
                : throw new InvalidOperationException($"Falta el tipo '{name}': ejecute antes RegisterTypes");

            return await MigrationRunner.RunAsync<List<TypeDamageDom>>(list.GetNormalIds(), async id =>
            {
                var type = await _pokemonProxy.GetType(id);
                var mainId = FindType(type.name);
                var relations = type.damage_relations;
                var all = new (Damage Damage, List<DamageRelation> Types)[]
                {
                    (Damage.HalfDamageTo, relations.half_damage_to),
                    (Damage.DoubleDamageTo, relations.double_damage_to),
                    (Damage.DoubleDamageFrom, relations.double_damage_from),
                    (Damage.HalfDamageFrom, relations.half_damage_from),
                    (Damage.NoDamageFrom, relations.no_damage_from),
                    (Damage.NoDamageTo, relations.no_damage_to),
                };
                var add = all
                    .SelectMany(x => x.Types.Select(t => new { PokemonTypeMainId = mainId, PokemonTypeToId = FindType(t.name), x.Damage }))
                    .Where(x => !existing.Contains(x))
                    .Select(x => TypeDamageDom.Create(x.PokemonTypeMainId, x.PokemonTypeToId, x.Damage))
                    .ToList();
                return add.Any() ? add : null;
            }, block => _typeDamageRepository.AddBlockAsync(block.SelectMany(x => x).ToList()), cancellationToken);
        }
    }
}
