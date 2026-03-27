using Common.Core.Base;
using Common.Core.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.Team.Create
{
    public record TeamCreateCommand :IRequest<ResultT<BaseResponseDTO>>
    {
        public string Name { get;  set; } = string.Empty;
    }
}
