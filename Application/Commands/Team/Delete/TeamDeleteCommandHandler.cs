using Application.Interfaces;
using Application.Repositories;
using Common.Core.Application.Helper;
using Common.Core.Base;
using Common.Core.Result;
using MediatR;

namespace Application.Commands.Team.Delete
{
    internal class TeamDeleteCommandHandler : IRequestHandler<TeamDeleteCommand, ResultT<BaseResponseDTO>>
    {
        private readonly ITeamRepository teamRepository;

        private readonly ICurrentUserService currentUserService;

        private readonly DateTimeHelper dateTimeHelper = new DateTimeHelper();

        public TeamDeleteCommandHandler(ITeamRepository teamRepository, ICurrentUserService currentUserService)
        {
            this.teamRepository = teamRepository;
            this.currentUserService = currentUserService;
        }

        public async Task<ResultT<BaseResponseDTO>> Handle(TeamDeleteCommand request, CancellationToken cancellationToken)
        {
            var team = await teamRepository.GetEntityAsync(x => x.Id == request.TeamId &&
                x.Deleted == null && x.IdentityUserId == currentUserService.IdentityId);
            if (team == null)
                return ResultT<BaseResponseDTO>.Failure(
                    ConfigurationErrors.NotFound(request.TeamId));

            // Borrado lógico: UpdateAsync y no DeleteAsync, que eliminaría la fila
            team.Delete(dateTimeHelper.DateTimePst());
            await teamRepository.UpdateAsync(team);
            return ResultT<BaseResponseDTO>.Success(new BaseResponseDTO { Succeeded = true, Message = "Team Deleted" });
        }
    }
}
