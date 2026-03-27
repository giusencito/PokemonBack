using Domain.TeamAggregate;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configuration
{
    internal class TeamPokemonConfiguration
    {
        public TeamPokemonConfiguration(EntityTypeBuilder<TeamPokemon> entityTypeBuilder)
        {
            entityTypeBuilder.HasKey(x => new { x.TeamId, x.PokemonSpecieId });
            entityTypeBuilder.Property(x => x.Order).IsRequired();

        }
    }
}
