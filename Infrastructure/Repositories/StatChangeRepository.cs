using Application.Repositories;
using Domain.MoveAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    internal class StatChangeRepository : RepositoryBase<StatChange>, IStatChangeRepository
    {
        public StatChangeRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
