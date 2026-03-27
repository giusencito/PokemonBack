using Domain.MoveAggregate;
using Domain.TypeAggregate;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configuration
{
    internal class PokemonTypeConfiguration
    {
        public PokemonTypeConfiguration(EntityTypeBuilder<PokemonType> entityTypeBuilder)
        {
            entityTypeBuilder.HasKey(x => new { x.TypeId, x.PokemonSpecieId });
          

        }
    }
}
