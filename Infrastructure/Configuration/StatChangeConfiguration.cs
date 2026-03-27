using Domain.MoveAggregate;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configuration
{
    internal class StatChangeConfiguration
    {
        public StatChangeConfiguration(EntityTypeBuilder<StatChange> entityTypeBuilder)
        {
            entityTypeBuilder.HasKey(x => x.Id);
            entityTypeBuilder.Property(x => x.Stat)
            .IsRequired();
            entityTypeBuilder.Property(x => x.Amount)
           .IsRequired();
        }
    }
}
