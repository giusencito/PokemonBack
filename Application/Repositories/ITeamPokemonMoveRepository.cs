using Common.Core.Base;
using Domain.TeamAggregate;

namespace Application.Repositories
{
    public interface ITeamPokemonMoveRepository : IRepositoryBase<TeamPokemonMove>
    {
        /// <summary>
        /// Sustituye los movimientos de las posiciones indicadas. Debe llamarse dentro de una transacción.
        /// </summary>
        Task ReplaceAsync(Guid teamId, List<byte> orders, List<TeamPokemonMove> moves);
    }
}
