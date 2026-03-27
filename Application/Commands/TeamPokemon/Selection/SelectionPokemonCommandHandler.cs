using Application.Interfaces;
using Application.Repositories;
using Common.Core.Base;
using Common.Core.Result;
using Domain.SpecieAggregate;
using MediatR;
using TeamPokemonDom = Domain.TeamAggregate.TeamPokemon;


namespace Application.Commands.TeamPokemon.Selection
{
    internal class SelectionPokemonCommandHandler : IRequestHandler<SelectionPokemonCommand, ResultT<BaseResponseDTO>>
    {
        private readonly ITeamRepository teamRepository;

        private readonly ITeamPokemonRepository pokemonRepository;

        private readonly ICurrentUserService currentUserService;

        public SelectionPokemonCommandHandler(ITeamRepository teamRepository, ITeamPokemonRepository pokemonRepository, ICurrentUserService currentUserService)
        {

            this.teamRepository = teamRepository;
            this.pokemonRepository = pokemonRepository;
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
            var requestByOrder = request.Pokemons.ToDictionary(x => x.Order);
            var existingOrderIds = pokemons.ToDictionary(x => x.Order, x => x.PokemonSpecieId);
            var incomingIds = request.Pokemons.Select(x => x.Id).ToHashSet();
            var conflictingIds = pokemons.Where(p => requestByOrder.TryGetValue(p.Order, out var req)
                && p.PokemonSpecieId != req.Id 
                && existingOrderIds
                .Any(e => e.Key != p.Order && incomingIds.Contains(e.Value))).ToList();
            if (conflictingIds.Any())
                return ResultT<BaseResponseDTO>.Failure(
                    ConfigurationErrors.Perzonalized("Team already contains one of the selected pokemons"));
            var toUpdate = pokemons.Where(p => requestByOrder.TryGetValue(p.Order, out var req)
                 && p.PokemonSpecieId != req.Id).Select(p =>{
                 p.setPokemonSpecieId(requestByOrder[p.Order].Id);
                 return p;}).ToList();
            if (toUpdate.Any())
                await pokemonRepository.UpdateRangeAsync(toUpdate);
            responseDTO.Message = "Selection Updated";
            return ResultT<BaseResponseDTO>.Success(responseDTO);




        }
    }
}
