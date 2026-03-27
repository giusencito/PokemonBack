using Application.Repositories;
using Domain.MoveAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    internal class MoveTargetRepository : RepositoryBase<MoveTarget>, IMoveTargetRepository
    {
        public MoveTargetRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
