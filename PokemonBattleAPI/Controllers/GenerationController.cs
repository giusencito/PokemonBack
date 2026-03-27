using Application.Queries.Generation.Combo;
using Application.Queries.Types.Combo;
using Common.Core.Base;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace PokemonBattleAPI.Controllers
{
    [Route("api/v1/[controller]s")]
    public class GenerationController : Controller
    {
        private readonly IMediator _mediator;
        public GenerationController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }
        [HttpGet("combo")]
        [ProducesResponseType(typeof(IEnumerable<ComboDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<ComboDTO>>> Combo([FromQuery] GenerationComboQuery query)
        {
            var res = await _mediator.Send(query);
            return Ok(res);
        }
    }
}
