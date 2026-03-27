using Application.Queries.Team;
using Common.Core.Base;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries.Types.Combo
{
    public record TypeComboQuery : IRequest<IEnumerable<ComboDTO>>
    {
    }
}
