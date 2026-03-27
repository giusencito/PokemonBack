using Application.Repositories;
using Common.Core.Result;
using Domain.SpecieAggregate;
using Domain.TypeAggregate;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries.PokemonDetail
{
    internal class PokemonDetailQueryHandler : IRequestHandler<PokemonDetailQuery, ResultT<PokemonDetailDTO>>
    {
        private readonly IPokemonSpecieRepository pokemonSpecieRepository;

        private readonly IPokemonTypeRepository pokemonTypeRepository;
        public PokemonDetailQueryHandler(IPokemonSpecieRepository pokemonSpecieRepository,IPokemonTypeRepository pokemonTypeRepository) { 
             this.pokemonSpecieRepository = pokemonSpecieRepository;
            this.pokemonTypeRepository = pokemonTypeRepository;
        }
      
        private static string GetRange(bool isBaby,bool isLegendary, bool isMythical)
        {
            return (isBaby, isLegendary,isMythical) switch
            {
                (true, false, true) => "Bebe Mitico",
                (true, true, false) => "Bebe Legendario",
                (true, _, _) => "Bebe",
                (_, true, _) => "Legendario",
                (_, _, true) => "Mitico",
                _ => "Normal"
            };

        }

        public async Task<ResultT<PokemonDetailDTO>> Handle(PokemonDetailQuery request, CancellationToken cancellationToken)
        {

            var pokemonDetail = await pokemonSpecieRepository.GetProjectedAsync(predicate: x => x.Id == request.PokemonId,
            selector: x => new PokemonDetailDTO
            {
                Id = request.PokemonId,
                Name = x.Name,
                Attack = x.Attack,
                HP = x.HP,
                Special = x.Special,
                SpecialDefense = x.SpecialDefense,
                Defense = x.Defense,
                Speed = x.Speed,
                Artwork = x.Artwork,
                Generation = x.PokemonGeneration.Region,
                Range = GetRange(x.isBaby, x.isLegendary, x.isMythical),
                PokemonDetailTypes = x.PokemonTypes.Select(t => new PokemonDetailTypeDTO
                {
                    Name = t.Type.Name,
                    Id = t.TypeId
                }).ToList()
            }
            );
            if (pokemonDetail == null)
                return ResultT<PokemonDetailDTO>.Failure(
                    ConfigurationErrors.NotFound(request.PokemonId));
            return ResultT<PokemonDetailDTO>.Success(pokemonDetail);

        }
    }
}
