using Domain.MoveAggregate;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configuration
{
    internal class MoveConfiguration
    {
        public MoveConfiguration(EntityTypeBuilder<Move> entityTypeBuilder)
        {
            entityTypeBuilder.HasKey(x => x.Id);
            entityTypeBuilder.Property(x => x.Accuracy);
            entityTypeBuilder.Property(x => x.Priority);
            entityTypeBuilder.Property(x => x.Power);
            entityTypeBuilder.Property(x => x.PP)
           .IsRequired();
            entityTypeBuilder.Property(x => x.PokemonMoveId)
          .IsRequired();
            entityTypeBuilder.Property(x => x.PokemonMoveName)
          .IsRequired();
            entityTypeBuilder.HasMany(tvc => tvc.PokemonMoves)
      .WithOne(x => x.Move)
      .HasForeignKey(vp => new { vp.MoveId })
      .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.ClientNoAction);
            entityTypeBuilder.HasMany(tvc => tvc.StatChanges)
     .WithOne(x => x.Move)
     .HasForeignKey(vp => new { vp.MoveId })
     .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.ClientNoAction);

        }
    }
}
