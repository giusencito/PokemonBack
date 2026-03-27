using Application.Interfaces;
using Application.Repositories;
using Domain.SpecieAggregate;
using MediatR;
using System.Linq.Expressions;
using TeamDom = Domain.TeamAggregate.Team;


namespace Application.Queries.Team
{
    internal class TeamListQueryHandler : IRequestHandler<TeamListQuery, IEnumerable<TeamListDTO>>
    {
        private readonly ITeamRepository teamRepository;

        private readonly ICurrentUserService currentUserService;

        public TeamListQueryHandler(ITeamRepository teamRepository, ICurrentUserService currentUserService)
        {
            this.teamRepository = teamRepository;
            this.currentUserService = currentUserService;
        }
        public async Task<IEnumerable<TeamListDTO>> Handle(TeamListQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<TeamDom, bool>> fTeam = x => x.Deleted == null && x.IdentityUserId == currentUserService.IdentityId;
            Func<IQueryable<TeamDom>, IOrderedQueryable<TeamDom>> qOrder = query => (IOrderedQueryable<TeamDom>)query
           .OrderBy(x=>x.isChosen);
            var list = await this.teamRepository.GetProjectedListAsync(predicate: fTeam,
                selector: x => new TeamListDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    Pokemons = x.TeamPokemons.Select(x => x.PokemonSpecie.Name)
                }, qOrder
             );
            return list;
        }
    }
}
