using Application.Repositories;
using MediatR;

using System.Linq.Expressions;
using TeamPokemonDom = Domain.TeamAggregate.TeamPokemon;

namespace Application.Queries.TeamPokemon
{
    internal class TeamPokemonListQueryHandler : IRequestHandler<TeamPokemonListQuery, IEnumerable<TeamPokemonListDTO>>
    {
        private readonly ITeamPokemonRepository teamPokemonRepository;

        public TeamPokemonListQueryHandler(ITeamPokemonRepository teamPokemonRepository)
        {
                this.teamPokemonRepository = teamPokemonRepository;
        }
        public async Task<IEnumerable<TeamPokemonListDTO>> Handle(TeamPokemonListQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<TeamPokemonDom, bool>> fTeamPokemon = x => x.Deleted == null && x.TeamId==request.TeamId;
            Func<IQueryable<TeamPokemonDom>, IOrderedQueryable<TeamPokemonDom>> qOrder = query => (IOrderedQueryable<TeamPokemonDom>)query
            .OrderBy(x => x.Order);
            IReadOnlyList<TeamPokemonListDTO> list = await this.teamPokemonRepository.GetProjectedListAsync(predicate: fTeamPokemon,
               selector: x => new TeamPokemonListDTO
               {
                   SpecieId = x.PokemonSpecie.Id,
                   Name = x.PokemonSpecie.Name,
                   Artwork = x.PokemonSpecie.Artwork,
                   HP = x.PokemonSpecie.HP,
                   Order = x.Order
               }, qOrder
            );
            return list;
        }
    }
}
