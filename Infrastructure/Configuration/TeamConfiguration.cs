using Domain.TeamAggregate;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Infrastructure.Configuration
{
    internal class TeamConfiguration
    {
        public TeamConfiguration(EntityTypeBuilder<Team> entityTypeBuilder) {
            entityTypeBuilder.HasKey(x => new { x.Id });
            entityTypeBuilder.Property(x => x.Name).HasMaxLength(30)
            .IsRequired();
            entityTypeBuilder.Property(x => x.isChosen).IsRequired();
            entityTypeBuilder.HasMany(tvc => tvc.TeamPokemons).WithOne(x => x.Team)
            .HasForeignKey(vp => new { vp.TeamId })
            .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.ClientNoAction);

        }
    }
}
