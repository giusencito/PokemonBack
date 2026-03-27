using Application.Queries.PokemonDetail;
using Application.Repositories;
using Common.Core.Application.Helper;
using Common.Core.Pagination;
using Domain.SpecieAggregate;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries.PokemonList
{
    internal class PokemonListQueryHandler : IRequestHandler<PokemonListQuery, DataCollection<PokemonListDTO>>
    {
        private readonly IPokemonSpecieRepository pokemonSpecieRepository;

        private readonly PageHelper pageHelper = new PageHelper();

        public PokemonListQueryHandler(IPokemonSpecieRepository pokemonSpecieRepository)
        {
            this.pokemonSpecieRepository = pokemonSpecieRepository;
        }

        public async Task<DataCollection<PokemonListDTO>> Handle(PokemonListQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<PokemonSpecie, bool>> fPokemonSpecie = x => x.Deleted == null &&
           (request.PokemonGenerationId == null || !request.PokemonGenerationId.Any() || request.PokemonGenerationId.Contains(x.PokemonGenerationId)) &&
           (request.PokemonTypeId == null || !request.PokemonTypeId.Any() || x.PokemonTypes.Any(t => request.PokemonTypeId.Contains(t.TypeId))) &&
           (request.isBaby == null || request.isBaby == x.isBaby) &&
           (request.isLegendary == null || request.isLegendary == x.isLegendary) &&
           (request.isMythical == null || request.isMythical == x.isMythical) &&
           (request.Name == null ||
            EF.Functions.Like(x.Name.ToLower(), $"%{request.Name.ToLower()}%"));

            int count = await pokemonSpecieRepository.GetCountAsync(fPokemonSpecie);
            if (count == 0)
            {
                return new DataCollection<PokemonListDTO>();
            }
            Func<IQueryable<PokemonSpecie>, IOrderedQueryable<PokemonSpecie>> qOrder = query => (IOrderedQueryable<PokemonSpecie>)query
            .Skip(request.Skip).Take(request.Take);
            var pokemons = await pokemonSpecieRepository.GetProjectedListAsync(predicate: fPokemonSpecie,
                selector: x => new PokemonListDTO { 
                    Id = x.Id,
                    Name = x.Name,
                    Artwork = x.Artwork,
                    Types = x.PokemonTypes.Select(t => new PokemonListTypeDTO
                    {
                        Name = t.Type.Name,
                        Color = t.Type.Color ?? "#777"
                    }).ToList()
                },orderBy : qOrder
                );
            
            return new DataCollection<PokemonListDTO>()
            {
                Items = pokemons,
                Total = count,
                Page = (request.Skip / request.Take) + 1,
                Pages = pageHelper.calcularPages(request.Take, count),
            };


        }
    }
}
