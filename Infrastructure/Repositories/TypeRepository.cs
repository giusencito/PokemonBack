using Application.Repositories;
using Domain.MoveAggregate;
using Domain.TypeAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Type = Domain.TypeAggregate.Type;

namespace Infrastructure.Repositories
{
    internal class TypeRepository : RepositoryBase<Type>, ITypeRepository
    {
        public TypeRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
