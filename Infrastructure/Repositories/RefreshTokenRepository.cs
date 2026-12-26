using Application.Repositories;
using Domain.UserAggregate;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal class RefreshTokenRepository : RepositoryBase<RefreshToken>, IRefreshTokenRepository
    {
        public RefreshTokenRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<bool> TryRevokeAsync(Guid id)
        {
            var now = DateTime.UtcNow;
            var updated = await _dbContext.RefreshTokens
                .Where(x => x.Id == id && x.RevokedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, now));
            return updated == 1;
        }

        public async Task RevokeSessionAsync(Guid sessionId)
        {
            var now = DateTime.UtcNow;
            await _dbContext.RefreshTokens
                .Where(x => x.SessionId == sessionId && x.RevokedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, now));
        }

        public async Task DeleteExpiredAsync(string identityUserId)
        {
            var now = DateTime.UtcNow;
            await _dbContext.RefreshTokens
                .Where(x => x.IdentityUserId == identityUserId && x.ExpiresAt < now)
                .ExecuteDeleteAsync();
        }
    }
}
