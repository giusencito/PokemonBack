using Application.Interfaces;
using Application.Repositories;
using Common.Core.Base;
using Common.Core.Result;
using MediatR;

using System.Linq.Expressions;
using TeamDom = Domain.TeamAggregate.Team;


namespace Application.Commands.Team.UpdateChosen
{
    internal class UpdateChosenCommandHandler : IRequestHandler<UpdateChosenCommand, ResultT<BaseResponseDTO>>
    {
        private readonly ITeamRepository teamRepository;

        private readonly ITeamPokemonRepository pokemonRepository;

        private readonly ICurrentUserService currentUserService;

        public UpdateChosenCommandHandler(ITeamRepository teamRepository, ITeamPokemonRepository pokemonRepository,ICurrentUserService currentUserService)
        {

            this.teamRepository = teamRepository;
            this.pokemonRepository = pokemonRepository;
            this.currentUserService = currentUserService;
        }
        public async Task<ResultT<BaseResponseDTO>> Handle(UpdateChosenCommand request, CancellationToken cancellationToken)
        {
            var team = await teamRepository.GetEntityAsync(x => x.Id == request.TeamId &&
            x.Deleted == null && x.ApplicationUser.UserName == currentUserService.UserName);
            if (team == null)
                return ResultT<BaseResponseDTO>.Failure(
                    ConfigurationErrors.NotFound(request.TeamId));
            var pokemons = await pokemonRepository.GetCountAsync(x=>x.Deleted==null && x.TeamId == request.TeamId);
            if(pokemons != 6) {
                return ResultT<BaseResponseDTO>.Failure(
                   ConfigurationErrors.Perzonalized("Your Team is not ready"));
            }
            using (var transaction = await teamRepository.BeginTransactionAsync())
            {
                var teamsToUpdate = new List<TeamDom> { team };
                team.SetChossen(true);
                var currentChosenTeams = await teamRepository.GetAsync(x => x.Deleted == null &&
                x.isChosen == true && x.Id != request.TeamId && x.ApplicationUser.UserName == currentUserService.UserName);
                foreach (var currentChosenTeam in currentChosenTeams)
                {
                    currentChosenTeam.SetChossen(false);
                    teamsToUpdate.Add(currentChosenTeam);
                }
                await teamRepository.UpdateRangeAsync(teamsToUpdate);
                await transaction.CommitAsync();
                BaseResponseDTO responseDTO = new BaseResponseDTO();
                responseDTO.Succeeded = true;
                responseDTO.Message = "Teams Updated";
                return ResultT<BaseResponseDTO>.Success(responseDTO);
            }

        }
    }
}
