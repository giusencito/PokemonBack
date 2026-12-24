using Common.Core.Base;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.Migration.PokemonMove
{
    public record PokemonMoveMigrationCommand : IRequest<MigrationResultDTO>
    {
        public int Skip { get; set; }
        public int Take { get; set; }
    }
}
