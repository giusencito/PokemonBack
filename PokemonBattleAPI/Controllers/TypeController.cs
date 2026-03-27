using Application.Queries.Team;
using Application.Queries.Types.Combo;
using Common.Core.Base;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace PokemonBattleAPI.Controllers
{
    [Route("api/v1/[controller]s")]
    public class TypeController : Controller
    {
        private readonly IMediator _mediator;
        public TypeController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }
        [HttpGet("combo")]
        [ProducesResponseType(typeof(IEnumerable<ComboDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<ComboDTO>>> Combo([FromQuery] TypeComboQuery query)
        {
            var res = await _mediator.Send(query);
            return Ok(res);
        }
    }
}
