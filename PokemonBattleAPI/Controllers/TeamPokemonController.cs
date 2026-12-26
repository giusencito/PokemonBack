using Application.Commands.Team.Create;
using Application.Commands.TeamPokemon.Selection;
using Application.Queries.Team;
using Application.Queries.TeamPokemon;
using Common.Core.Base;
using Common.Core.Result;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace PokemonBattleAPI.Controllers
{
    [Route("api/v1/[controller]s")]
    public class TeamPokemonController : Controller
    {
        private readonly IMediator _mediator;
        public TeamPokemonController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(IEnumerable<TeamPokemonListDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<TeamListDTO>>> GetById([FromRoute] Guid id)
        {
            var query = new TeamPokemonListQuery(id);
            var res = await _mediator.Send(query);
            return Ok(res);
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultT<BaseResponseDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ResultT<BaseResponseDTO>>> SelectPokemon([FromBody] SelectionPokemonCommand command)
        {
            var res = await _mediator.Send(command);
            return res.IsSuccess ? Ok(res) : BadRequest(res.Error);
        }
    }
}
