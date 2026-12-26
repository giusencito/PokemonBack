using Application.Queries.PokemonDetail;
using Application.Repositories;
using Common.Core.Result;
using Domain.TypeAggregate.@enum;
using MediatR;

namespace Application.Queries.PokemonEffectiveness
{
    internal class PokemonEffectivenessQueryHandler : IRequestHandler<PokemonEffectivenessQuery, ResultT<PokemonEffectivenessDTO>>
    {
        private readonly IPokemonSpecieRepository pokemonSpecieRepository;

        private readonly ITypeDamageRepository typeDamageRepository;

        public PokemonEffectivenessQueryHandler(IPokemonSpecieRepository pokemonSpecieRepository, ITypeDamageRepository typeDamageRepository)
        {
            this.pokemonSpecieRepository = pokemonSpecieRepository;
            this.typeDamageRepository = typeDamageRepository;
        }

        private static decimal GetMultiplier(Damage damage) => damage switch
        {
            Damage.DoubleDamageFrom => 2m,
            Damage.HalfDamageFrom => 0.5m,
            Damage.NoDamageFrom => 0m,
            _ => 1m
        };

        public async Task<ResultT<PokemonEffectivenessDTO>> Handle(PokemonEffectivenessQuery request, CancellationToken cancellationToken)
        {
            var pokemon = await pokemonSpecieRepository.GetProjectedAsync(
                predicate: x => x.Id == request.PokemonId && x.Deleted == null,
                selector: x => new PokemonEffectivenessDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    Types = x.PokemonTypes.Select(t => new PokemonDetailTypeDTO
                    {
                        Id = t.TypeId,
                        Name = t.Type.Name
                    }).ToList()
                });
            if (pokemon == null)
                return ResultT<PokemonEffectivenessDTO>.Failure(
                    ConfigurationErrors.NotFound(request.PokemonId));

            var typeIds = pokemon.Types.Select(x => x.Id).ToList();
            var damages = await typeDamageRepository.GetProjectedListAsync(
                predicate: x => typeIds.Contains(x.PokemonTypeMainId) && x.Deleted == null,
                selector: x => new { x.PokemonTypeToId, x.PokemonTypeTo.Name, x.Damage });

            // Con dos tipos se multiplican: x2 y x2 es x4, x2 y x0.5 se anulan, y x0 gana siempre
            var received = damages
                .Where(x => x.Damage is Damage.DoubleDamageFrom or Damage.HalfDamageFrom or Damage.NoDamageFrom)
                .GroupBy(x => new { x.PokemonTypeToId, x.Name })
                .Select(g => new TypeMultiplierDTO
                {
                    Id = g.Key.PokemonTypeToId,
                    Name = g.Key.Name,
                    Multiplier = g.Aggregate(1m, (total, x) => total * GetMultiplier(x.Damage))
                })
                .OrderBy(x => x.Name)
                .ToList();

            pokemon.Weaknesses = received.Where(x => x.Multiplier > 1).OrderByDescending(x => x.Multiplier).ToList();
            pokemon.Resistances = received.Where(x => x.Multiplier > 0 && x.Multiplier < 1).OrderBy(x => x.Multiplier).ToList();
            pokemon.Immunities = received.Where(x => x.Multiplier == 0).ToList();
            pokemon.Strengths = damages
                .Where(x => x.Damage == Damage.DoubleDamageTo)
                .DistinctBy(x => x.PokemonTypeToId)
                .Select(x => new TypeMultiplierDTO { Id = x.PokemonTypeToId, Name = x.Name, Multiplier = 2m })
                .OrderBy(x => x.Name)
                .ToList();
            return ResultT<PokemonEffectivenessDTO>.Success(pokemon);
        }
    }
}
