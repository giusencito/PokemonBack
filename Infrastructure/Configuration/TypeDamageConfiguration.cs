using Domain.TypeAggregate;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configuration
{
    internal class TypeDamageConfiguration
    {
        public TypeDamageConfiguration(EntityTypeBuilder<TypeDamage> entityTypeBuilder)
        {
            entityTypeBuilder.HasKey(x => new { x.PokemonTypeMainId, x.PokemonTypeToId,x.Damage });
        }
    }
}
