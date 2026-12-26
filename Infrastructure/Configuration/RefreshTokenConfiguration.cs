using Domain.UserAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration
{
    internal class RefreshTokenConfiguration
    {
        public RefreshTokenConfiguration(EntityTypeBuilder<RefreshToken> entityTypeBuilder)
        {
            entityTypeBuilder.HasKey(x => x.Id);
            entityTypeBuilder.Property(x => x.TokenHash).HasMaxLength(64).IsRequired();
            entityTypeBuilder.HasIndex(x => x.TokenHash).IsUnique();
            entityTypeBuilder.HasIndex(x => x.SessionId);
            entityTypeBuilder.HasOne(x => x.ApplicationUser)
                .WithMany()
                .HasForeignKey(x => x.IdentityUserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
