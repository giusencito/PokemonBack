using Application.Repositories;
using Domain.MoveAggregate;
using Domain.SpecieAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    internal class PokemonGenerationRepository : RepositoryBase<PokemonGeneration>, IPokemonGenerationRepository
    {
        public PokemonGenerationRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
