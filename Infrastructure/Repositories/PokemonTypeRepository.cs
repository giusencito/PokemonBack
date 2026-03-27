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
    internal class PokemonTypeRepository : RepositoryBase<PokemonType>, IPokemonTypeRepository
    {
        public PokemonTypeRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
