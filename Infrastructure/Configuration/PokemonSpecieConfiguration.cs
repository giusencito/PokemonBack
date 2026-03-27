using Domain.MoveAggregate;
using Domain.SpecieAggregate;
using Domain.TypeAggregate;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configuration
{
    internal class PokemonSpecieConfiguration
    {
        public PokemonSpecieConfiguration(EntityTypeBuilder<PokemonSpecie> entityTypeBuilder)
        {
            entityTypeBuilder.HasKey(x => x.Id);
            entityTypeBuilder.Property(x => x.SpecieId)
            .IsRequired();
            entityTypeBuilder.Property(x => x.Name)
           .IsRequired();
            entityTypeBuilder.Property(x => x.Back)
           .IsRequired();
            entityTypeBuilder.Property(x => x.Front)
           .IsRequired();
            entityTypeBuilder.Property(x => x.Artwork)
           .IsRequired();
            entityTypeBuilder.Property(x => x.HP)
           .IsRequired();
            entityTypeBuilder.Property(x => x.Attack)
          .IsRequired();
            entityTypeBuilder.Property(x => x.Special)
          .IsRequired();
            entityTypeBuilder.Property(x => x.Defense)
        .IsRequired();
            entityTypeBuilder.Property(x => x.SpecialDefense)
      .IsRequired();
            entityTypeBuilder.Property(x => x.Speed)
      .IsRequired();
            entityTypeBuilder.Property(x => x.isBaby)
      .IsRequired();
            entityTypeBuilder.Property(x => x.isMythical)
     .IsRequired();
            entityTypeBuilder.Property(x => x.isLegendary)
     .IsRequired();
            entityTypeBuilder.HasMany(tvc => tvc.PreviousPokemons)
             .WithOne(x => x.PreviousPokemon)
             .HasForeignKey(vp => new { vp.PreviousPokemonId })
              .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.ClientNoAction);
            entityTypeBuilder.HasMany(tvc => tvc.NextPokemons)
             .WithOne(x => x.NextPokemon)
             .HasForeignKey(vp => new { vp.NextPokemonId })
              .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.ClientNoAction);
            entityTypeBuilder.HasMany(tvc => tvc.PokemonMoves)
  .WithOne(x => x.PokemonSpecie)
  .HasForeignKey(vp => new { vp.PokemonSpecieId })
  .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.ClientNoAction);
            entityTypeBuilder.HasMany(tvc => tvc.PokemonTypes)
.WithOne(x => x.PokemonSpecie)
.HasForeignKey(vp => new { vp.PokemonSpecieId })
.OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.ClientNoAction);
            entityTypeBuilder.HasMany(tvc => tvc.TeamPokemons)
.WithOne(x => x.PokemonSpecie)
.HasForeignKey(vp => new { vp.PokemonSpecieId })
.OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.ClientNoAction);

        }
    }
}


