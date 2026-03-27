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
    internal class PokemonMoveConfiguration
    {
        public PokemonMoveConfiguration(EntityTypeBuilder<PokemonMove> entityTypeBuilder)
        {
            entityTypeBuilder.HasKey(x => new { x.MoveId, x.PokemonSpecieId });
        
        }
    }
}
