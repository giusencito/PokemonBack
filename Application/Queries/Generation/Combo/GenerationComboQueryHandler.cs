using Application.Queries.Types.Combo;
using Application.Repositories;
using Common.Core.Base;
using MediatR;

using System.Linq.Expressions;
using GenerationDom = Domain.SpecieAggregate.PokemonGeneration;


namespace Application.Queries.Generation.Combo
{
    internal class GenerationComboQueryHandler : IRequestHandler<GenerationComboQuery, IEnumerable<ComboDTO>>
    {
        private readonly IPokemonGenerationRepository pokemonGenerationRepository;

         public GenerationComboQueryHandler(IPokemonGenerationRepository pokemonGenerationRepository) {
           this.pokemonGenerationRepository = pokemonGenerationRepository;
        }
        public async Task<IEnumerable<ComboDTO>> Handle(GenerationComboQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<GenerationDom, bool>> fType = x => x.Deleted == null;
            Func<IQueryable<GenerationDom>, IOrderedQueryable<GenerationDom>> qOrder = query => (IOrderedQueryable<GenerationDom>)query
           .OrderBy(x => x.Name);
            var list = await this.pokemonGenerationRepository.GetProjectedListAsync(predicate: fType,
                selector: x => new ComboDTO
                {
                    Key = x.Id,
                    Text = x.Name,
                }, qOrder
             );
            return list;
        }
    }
}
