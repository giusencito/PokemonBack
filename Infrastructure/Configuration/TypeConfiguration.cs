using Type= Domain.TypeAggregate;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configuration
{
    internal class TypeConfiguration
    {
        public TypeConfiguration(EntityTypeBuilder<Type.Type> entityTypeBuilder)
        {
            entityTypeBuilder.HasKey(x => x.Id);
            entityTypeBuilder.Property(x => x.Name)
            .IsRequired();
            entityTypeBuilder.Property(x => x.PokemonTypeId)
      .IsRequired();
            entityTypeBuilder.Property(x => x.PokemonTypeName)
          .IsRequired();
            entityTypeBuilder.HasMany(tvc => tvc.PokemonTypeMains)
            .WithOne(x => x.PokemonTypeMain)
            .HasForeignKey(vp => new { vp.PokemonTypeMainId })
            .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.ClientNoAction);
            entityTypeBuilder.HasMany(tvc => tvc.PokemonTypeTos)
             .WithOne(x => x.PokemonTypeTo)
             .HasForeignKey(vp => new { vp.PokemonTypeToId })
              .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.ClientNoAction);
            entityTypeBuilder.HasMany(tvc => tvc.Moves)
             .WithOne(x => x.Type)
             .HasForeignKey(vp => new { vp.TypeId })
              .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.ClientNoAction);
        }
    }
}
