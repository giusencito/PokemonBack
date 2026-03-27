using Application.Repositories;
using Domain.MoveAggregate;
using Domain.TypeAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    internal class TypeDamageRepository : RepositoryBase<TypeDamage>, ITypeDamageRepository
    {
        public TypeDamageRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
