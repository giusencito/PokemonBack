using Application.Commands.Team.Create;
using Application.Commands.Team.UpdateChosen;
using Application.Queries.PokemonDetail;
using Application.Queries.Team;
using Common.Core.Base;
using Common.Core.Result;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace PokemonBattleAPI.Controllers
{
    [Route("api/v1/[controller]s")]
    public class TeamController : Controller
    {
        private readonly IMediator _mediator;
        public TeamController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }
        [HttpGet("myteam")]
        [ProducesResponseType(typeof(IEnumerable<TeamListDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<TeamListDTO>>> GetById()
        {
            var query = new TeamListQuery();
            var res = await _mediator.Send(query);
            return Ok(res) ;
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultT<BaseResponseDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ResultT<BaseResponseDTO>>> CreateTeam([FromBody] TeamCreateCommand command)
        {
            var res = await _mediator.Send(command);
            return res.IsSuccess ? Ok(res) : BadRequest(res.Error);
        }
        [HttpPatch]
        [ProducesResponseType(typeof(ResultT<BaseResponseDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ResultT<BaseResponseDTO>>> UpdateChosen([FromBody] UpdateChosenCommand command)
        {
            var res = await _mediator.Send(command);
            return res.IsSuccess ? Ok(res) : BadRequest(res.Error);
        }

    }
}
