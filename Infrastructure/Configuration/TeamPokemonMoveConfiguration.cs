using Domain.TeamAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration
{
    internal class TeamPokemonMoveConfiguration
    {
        public TeamPokemonMoveConfiguration(EntityTypeBuilder<TeamPokemonMove> entityTypeBuilder)
        {
            entityTypeBuilder.HasKey(x => new { x.TeamId, x.Order, x.Slot });

            entityTypeBuilder.HasOne(x => x.TeamPokemon)
                .WithMany(x => x.Moves)
                .HasForeignKey(x => new { x.TeamId, x.Order })
                .OnDelete(DeleteBehavior.Cascade);

            entityTypeBuilder.HasOne(x => x.Move)
                .WithMany()
                .HasForeignKey(x => x.MoveId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
