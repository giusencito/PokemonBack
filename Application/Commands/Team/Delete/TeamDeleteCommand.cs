using Common.Core.Base;
using Common.Core.Result;
using MediatR;

namespace Application.Commands.Team.Delete
{
    public record TeamDeleteCommand : IRequest<ResultT<BaseResponseDTO>>
    {
        public TeamDeleteCommand(Guid TeamId)
        {
            this.TeamId = TeamId;
        }
        public Guid TeamId { get; set; }
    }
}
