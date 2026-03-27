using Common.Core.Base;
using Common.Core.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.Team.UpdateChosen
{
    public record UpdateChosenCommand : IRequest<ResultT<BaseResponseDTO>>
    {
        public Guid TeamId { get; set; }

    }
}
