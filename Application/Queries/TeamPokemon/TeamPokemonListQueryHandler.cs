using Application.Interfaces;
using Application.Repositories;
using MediatR;

using System.Linq.Expressions;
using TeamPokemonDom = Domain.TeamAggregate.TeamPokemon;

namespace Application.Queries.TeamPokemon
{
    internal class TeamPokemonListQueryHandler : IRequestHandler<TeamPokemonListQuery, IEnumerable<TeamPokemonListDTO>>
    {
        private readonly ITeamPokemonRepository teamPokemonRepository;

        private readonly ICurrentUserService currentUserService;

        public TeamPokemonListQueryHandler(ITeamPokemonRepository teamPokemonRepository, ICurrentUserService currentUserService)
        {
                this.teamPokemonRepository = teamPokemonRepository;
                this.currentUserService = currentUserService;
        }
        public async Task<IEnumerable<TeamPokemonListDTO>> Handle(TeamPokemonListQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<TeamPokemonDom, bool>> fTeamPokemon = x => x.Deleted == null && x.TeamId==request.TeamId
                && x.Team.Deleted == null && x.Team.IdentityUserId == currentUserService.IdentityId;
            Func<IQueryable<TeamPokemonDom>, IOrderedQueryable<TeamPokemonDom>> qOrder = query => (IOrderedQueryable<TeamPokemonDom>)query
            .OrderBy(x => x.Order);
            IReadOnlyList<TeamPokemonListDTO> list = await this.teamPokemonRepository.GetProjectedListAsync(predicate: fTeamPokemon,
               selector: x => new TeamPokemonListDTO
               {
                   Order = x.Order,
                   SpecieId = x.PokemonSpecieId,
                   Name = x.PokemonSpecie.Name,
                   Artwork = x.PokemonSpecie.Artwork,
                   Front = x.PokemonSpecie.Front,
                   Back = x.PokemonSpecie.Back,
                   HP = x.PokemonSpecie.HP,
                   Attack = x.PokemonSpecie.Attack,
                   Defense = x.PokemonSpecie.Defense,
                   Special = x.PokemonSpecie.Special,
                   SpecialDefense = x.PokemonSpecie.SpecialDefense,
                   Speed = x.PokemonSpecie.Speed,
                   Types = x.PokemonSpecie.PokemonTypes.Select(t => new PokemonDetailTypeDTO
                   {
                       Id = t.TypeId,
                       Name = t.Type.Name
                   }).ToList()
               }, qOrder
            );
            return list;
        }
    }
}
