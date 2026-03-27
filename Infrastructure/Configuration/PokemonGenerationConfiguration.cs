using Domain.MoveAggregate;
using Domain.SpecieAggregate;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configuration
{
    internal class PokemonGenerationConfiguration
    {
        public PokemonGenerationConfiguration(EntityTypeBuilder<PokemonGeneration> entityTypeBuilder)
        {
            entityTypeBuilder.HasKey(x => x.Id);
            entityTypeBuilder.Property(x => x.Name)
            .IsRequired();
            entityTypeBuilder.Property(x => x.Region)
           .IsRequired();
            entityTypeBuilder.Property(x => x.PokemonGenerationId)
           .IsRequired();
            entityTypeBuilder.Property(x => x.PokemonGenerationName)
           .IsRequired();
            entityTypeBuilder.HasMany(tvc => tvc.PokemonSpecies)
        .WithOne(x => x.PokemonGeneration)
        .HasForeignKey(vp => new { vp.PokemonGenerationId })
        .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.ClientNoAction);
        }
    }
}
