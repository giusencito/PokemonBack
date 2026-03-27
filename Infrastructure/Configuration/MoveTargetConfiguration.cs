using Domain.MoveAggregate;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configuration
{
    internal class MoveTargetConfiguration
    {
        public MoveTargetConfiguration(EntityTypeBuilder<MoveTarget> entityTypeBuilder)
        {
            entityTypeBuilder.HasKey(x => x.Id);
            entityTypeBuilder.Property(x => x.TargetDamage)
            .IsRequired();
            entityTypeBuilder.Property(x => x.Name)
           .IsRequired();
            entityTypeBuilder.Property(x => x.Description)
          .IsRequired();
            entityTypeBuilder.HasMany(tvc => tvc.Moves)
          .WithOne(x => x.MoveTarget)
          .HasForeignKey(vp => new { vp.MoveTargetId })
          .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.ClientNoAction);
        }
    }
}
