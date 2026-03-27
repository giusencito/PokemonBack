using Common.Core.Base;
using Common.Core.Pagination;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries.PokemonList
{
    public record PokemonListQuery : BaseFilter,IRequest<DataCollection<PokemonListDTO>>
    {
        public string Name { get;  set; } = string.Empty;
        public List<Guid>? PokemonTypeId { get; set; } = new List<Guid>();
        public List<Guid>? PokemonGenerationId { get;  set; } = new List<Guid>();
        public bool? isBaby { get;  set; }
        public bool? isLegendary { get;  set; }
        public bool? isMythical { get;  set; }
    }
}
