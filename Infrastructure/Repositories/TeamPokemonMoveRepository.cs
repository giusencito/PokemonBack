using Application.Repositories;
using Domain.TeamAggregate;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal class TeamPokemonMoveRepository : RepositoryBase<TeamPokemonMove>, ITeamPokemonMoveRepository
    {
        public TeamPokemonMoveRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        public async Task ReplaceAsync(Guid teamId, List<byte> orders, List<TeamPokemonMove> moves)
        {
            foreach (var order in orders)
                await _dbContext.TeamPokemonMoves
                    .Where(x => x.TeamId == teamId && x.Order == order)
                    .ExecuteDeleteAsync();
            await AddRangeAsync(moves);
        }
    }
}
