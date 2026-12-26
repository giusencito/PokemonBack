using Application.Interfaces;
using Application.Repositories;
using Common.Core.Base;
using Common.Core.Result;
using Domain.SpecieAggregate;
using MediatR;
using TeamPokemonDom = Domain.TeamAggregate.TeamPokemon;
using TeamPokemonMoveDom = Domain.TeamAggregate.TeamPokemonMove;


namespace Application.Commands.TeamPokemon.Selection
{
    internal class SelectionPokemonCommandHandler : IRequestHandler<SelectionPokemonCommand, ResultT<BaseResponseDTO>>
    {
        private readonly ITeamRepository teamRepository;

        private readonly ITeamPokemonRepository pokemonRepository;

        private readonly ITeamPokemonMoveRepository moveRepository;

        private readonly ICurrentUserService currentUserService;

        public SelectionPokemonCommandHandler(ITeamRepository teamRepository, ITeamPokemonRepository pokemonRepository, ITeamPokemonMoveRepository moveRepository, ICurrentUserService currentUserService)
        {

            this.teamRepository = teamRepository;
            this.pokemonRepository = pokemonRepository;
            this.moveRepository = moveRepository;
            this.currentUserService = currentUserService;
        }
        public async Task<ResultT<BaseResponseDTO>> Handle(SelectionPokemonCommand request, CancellationToken cancellationToken)
        {
            var team = await teamRepository.GetBooleanAsync(x => x.Id == request.TeamId &&
            x.Deleted == null && x.ApplicationUser.UserName == currentUserService.UserName);
            if (!team)
                return ResultT<BaseResponseDTO>.Failure(
                    ConfigurationErrors.NotFound(request.TeamId));
            if (request.Pokemons.Count != 6)
                return ResultT<BaseResponseDTO>.Failure(
               ConfigurationErrors.Perzonalized("Team needs 6 pokemon"));
            Func<IQueryable<TeamPokemonDom>, IOrderedQueryable<TeamPokemonDom>> qOrder =
              query => (IOrderedQueryable<TeamPokemonDom>)query.OrderBy(x => x.Order);
            var pokemons = await pokemonRepository.GetAsync(x => x.Deleted == null && x.TeamId == request.TeamId, qOrder);
            List<TeamPokemonDom> list = new List<TeamPokemonDom>();
            BaseResponseDTO responseDTO = new BaseResponseDTO();
            responseDTO.Succeeded = true;
            if (!pokemons.Any())
            {
               
                foreach (var pokemon in request.Pokemons)
                {
                    var pokNew = TeamPokemonDom.Create(pokemon.Id, request.TeamId, pokemon.Order);
                    list.Add(pokNew);
                }
                await pokemonRepository.AddRangeAsync(list);
                responseDTO.Message = "Selection Created";
                return ResultT<BaseResponseDTO>.Success(responseDTO);
            }
            var previousOrders = pokemons.ToLookup(x => x.PokemonSpecieId, x => x.Order);
            var requestByOrder = request.Pokemons.ToDictionary(x => x.Order);
            var toUpdate = pokemons.Where(p => requestByOrder.TryGetValue(p.Order, out var req)
                 && p.PokemonSpecieId != req.Id).Select(p =>{
                 p.setPokemonSpecieId(requestByOrder[p.Order].Id);
                 return p;}).ToList();
            if (toUpdate.Any())
            {
                // Los movimientos siguen a su Pokémon si solo cambia de posición, y se quitan si sale del equipo
                var currentMoves = await moveRepository.GetProjectedListAsync(x => x.TeamId == request.TeamId, x => new { x.Order, x.Slot, x.MoveId });
                var moves = toUpdate
                    .Where(p => previousOrders.Contains(p.PokemonSpecieId))
                    .SelectMany(p => currentMoves
                        .Where(m => m.Order == previousOrders[p.PokemonSpecieId].First())
                        .Select(m => TeamPokemonMoveDom.Create(request.TeamId, p.Order, m.Slot, m.MoveId)))
                    .ToList();
                using (var transaction = await pokemonRepository.BeginTransactionAsync())
                {
                    await pokemonRepository.UpdateRangeAsync(toUpdate);
                    await moveRepository.ReplaceAsync(request.TeamId, toUpdate.Select(x => x.Order).ToList(), moves);
                    await transaction.CommitAsync();
                }
            }
            responseDTO.Message = "Selection Updated";
            return ResultT<BaseResponseDTO>.Success(responseDTO);




        }
    }
}
