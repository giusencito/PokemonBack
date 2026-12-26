using Application.Interfaces;
using Application.Repositories;
using Common.Core.Base;
using Common.Core.Result;
using Domain.TeamAggregate;
using MediatR;

namespace Application.Commands.TeamPokemon.UpdateMoves
{
    internal class UpdateMovesCommandHandler : IRequestHandler<UpdateMovesCommand, ResultT<BaseResponseDTO>>
    {
        private readonly ITeamPokemonRepository teamPokemonRepository;

        private readonly ITeamPokemonMoveRepository teamPokemonMoveRepository;

        private readonly IPokemonMoveRepository pokemonMoveRepository;

        private readonly ICurrentUserService currentUserService;

        public UpdateMovesCommandHandler(ITeamPokemonRepository teamPokemonRepository, ITeamPokemonMoveRepository teamPokemonMoveRepository,
            IPokemonMoveRepository pokemonMoveRepository, ICurrentUserService currentUserService)
        {
            this.teamPokemonRepository = teamPokemonRepository;
            this.teamPokemonMoveRepository = teamPokemonMoveRepository;
            this.pokemonMoveRepository = pokemonMoveRepository;
            this.currentUserService = currentUserService;
        }

        public async Task<ResultT<BaseResponseDTO>> Handle(UpdateMovesCommand request, CancellationToken cancellationToken)
        {
            var pokemon = await teamPokemonRepository.GetEntityAsync(x => x.TeamId == request.TeamId &&
                x.Order == request.Order && x.Deleted == null &&
                x.Team.Deleted == null && x.Team.IdentityUserId == currentUserService.IdentityId);
            if (pokemon == null)
                return ResultT<BaseResponseDTO>.Failure(
                    ConfigurationErrors.NotFound($"Team {request.TeamId}, pokemon {request.Order}"));

            var learnable = await pokemonMoveRepository.GetCountAsync(x => x.Deleted == null &&
                x.PokemonSpecieId == pokemon.PokemonSpecieId && request.MoveIds.Contains(x.MoveId));
            if (learnable != request.MoveIds.Count)
                return ResultT<BaseResponseDTO>.Failure(
                    ConfigurationErrors.Perzonalized("The pokemon cannot learn all the selected moves"));

            var moves = request.MoveIds
                .Select((moveId, index) => TeamPokemonMove.Create(request.TeamId, request.Order, (byte)(index + 1), moveId))
                .ToList();
            using (var transaction = await teamPokemonMoveRepository.BeginTransactionAsync())
            {
                await teamPokemonMoveRepository.ReplaceAsync(request.TeamId, new List<byte> { request.Order }, moves);
                await transaction.CommitAsync();
            }
            return ResultT<BaseResponseDTO>.Success(new BaseResponseDTO { Succeeded = true, Message = "Moves Updated" });
        }
    }
}
