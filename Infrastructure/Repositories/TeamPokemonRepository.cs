using Application.Repositories;
using Domain.MoveAggregate;
using Domain.TeamAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    internal class TeamPokemonRepository : RepositoryBase<TeamPokemon>, ITeamPokemonRepository
    {
        public TeamPokemonRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
