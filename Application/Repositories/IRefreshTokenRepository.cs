using Common.Core.Base;
using Domain.UserAggregate;

namespace Application.Repositories
{
    public interface IRefreshTokenRepository : IRepositoryBase<RefreshToken>
    {
        /// <summary>
        /// Revoca el token. Devuelve false si ya estaba revocado, aunque lleguen dos peticiones a la vez.
        /// </summary>
        Task<bool> TryRevokeAsync(Guid id);
        Task RevokeSessionAsync(Guid sessionId);
        Task DeleteExpiredAsync(string identityUserId);
    }
}
