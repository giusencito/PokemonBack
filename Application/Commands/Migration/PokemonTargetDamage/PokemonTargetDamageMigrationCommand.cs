using Application.Proxies.Pokemon;
using Application.Repositories;
using Common.Core.Base;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.Migration.PokemonTargetDamage
{
    public record PokemonTargetDamageMigrationCommand: IRequest<MigrationResultDTO>
    {
       
    }
}
