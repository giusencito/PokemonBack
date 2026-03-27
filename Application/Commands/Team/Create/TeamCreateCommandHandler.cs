using Application.Interfaces;
using Application.Queries.PokemonDetail;
using Application.Repositories;
using Common.Core.Base;
using Common.Core.Result;
using Domain.UserAggregate;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Linq.Expressions;
using TeamDom = Domain.TeamAggregate.Team;


namespace Application.Commands.Team.Create
{
    internal class TeamCreateCommandHandler : IRequestHandler<TeamCreateCommand, ResultT<BaseResponseDTO>>
    {
        private readonly ITeamRepository teamRepository;

        private readonly ICurrentUserService currentUserService;

        private readonly UserManager<ApplicationUser> _userManager;

        public TeamCreateCommandHandler(ITeamRepository teamRepository, ICurrentUserService currentUserService,UserManager<ApplicationUser> userManager) {
         
            this.teamRepository = teamRepository;
            this.currentUserService = currentUserService;
            _userManager = userManager;
        }
        public async Task<ResultT<BaseResponseDTO>> Handle(TeamCreateCommand request, CancellationToken cancellationToken)
        {
            Expression<Func<TeamDom, bool>> fTeamCount = x => x.Deleted == null && x.ApplicationUser.Id == currentUserService.IdentityId;
            int count = await teamRepository.GetCountAsync(fTeamCount);
            if (count >= 4) {
                return ResultT<BaseResponseDTO>.Failure(
                   ConfigurationErrors.Perzonalized("You have the maximum teams"));
            }
            var identityUser = await _userManager.FindByNameAsync(currentUserService.UserName);
            if (identityUser == null) {
                return ResultT<BaseResponseDTO>.Failure(
                   ConfigurationErrors.NotFound(currentUserService.UserName));
            }
            using (var transaction = await teamRepository.BeginTransactionAsync())
            {
                bool chosen = count == 0 ? true : false;
                var team = TeamDom.Create(request.Name, chosen, identityUser.Id);
                await teamRepository.AddAsync(team);
                await transaction.CommitAsync();
                BaseResponseDTO responseDTO = new BaseResponseDTO();
                responseDTO.Succeeded = true;
                responseDTO.Message = "Teams Created";
                return ResultT<BaseResponseDTO>.Success(responseDTO);
            }
               
        }
    }
}
