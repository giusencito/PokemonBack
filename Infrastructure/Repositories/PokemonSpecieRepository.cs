using Application.Repositories;
using Domain.MoveAggregate;
using Domain.SpecieAggregate;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    internal class PokemonSpecieRepository : RepositoryBase<PokemonSpecie>, IPokemonSpecieRepository
    {
        public PokemonSpecieRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
       
    }
}
