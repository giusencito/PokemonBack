using Common.Core.Base;

namespace Domain.UserAggregate
{
    public class RefreshToken : EntityBase
    {
        public Guid Id { get; private set; }
        public string IdentityUserId { get; private set; } = string.Empty;
        public ApplicationUser ApplicationUser { get; private set; }
        // Común a todos los tokens que salen del mismo inicio de sesión
        public Guid SessionId { get; private set; }
        // Solo se guarda el hash: el token original únicamente lo tiene el cliente
        public string TokenHash { get; private set; } = string.Empty;
        // En UTC
        public DateTime ExpiresAt { get; private set; }
        public DateTime? RevokedAt { get; private set; }

        public static RefreshToken Create(string IdentityUserId, Guid SessionId, string TokenHash, DateTime ExpiresAt)
        {
            return new RefreshToken()
            {
                IdentityUserId = IdentityUserId,
                SessionId = SessionId,
                TokenHash = TokenHash,
                ExpiresAt = ExpiresAt
            };
        }
    }
}
