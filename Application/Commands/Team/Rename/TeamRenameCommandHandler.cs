using Application.Interfaces;
using Application.Repositories;
using Common.Core.Base;
using Common.Core.Result;
using MediatR;

namespace Application.Commands.Team.Rename
{
    internal class TeamRenameCommandHandler : IRequestHandler<TeamRenameCommand, ResultT<BaseResponseDTO>>
    {
        private readonly ITeamRepository teamRepository;

        private readonly ICurrentUserService currentUserService;

        public TeamRenameCommandHandler(ITeamRepository teamRepository, ICurrentUserService currentUserService)
        {
            this.teamRepository = teamRepository;
            this.currentUserService = currentUserService;
        }

        public async Task<ResultT<BaseResponseDTO>> Handle(TeamRenameCommand request, CancellationToken cancellationToken)
        {
            var team = await teamRepository.GetEntityAsync(x => x.Id == request.TeamId &&
                x.Deleted == null && x.IdentityUserId == currentUserService.IdentityId);
            if (team == null)
                return ResultT<BaseResponseDTO>.Failure(
                    ConfigurationErrors.NotFound(request.TeamId));

            team.Rename(request.Name.Trim());
            await teamRepository.UpdateAsync(team);
            return ResultT<BaseResponseDTO>.Success(new BaseResponseDTO { Succeeded = true, Message = "Team Renamed" });
        }
    }
}
