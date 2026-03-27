using Application.Commands.Migration.Generation;
using Application.Queries.PokemonDetail;
using Application.Queries.PokemonList;
using Common.Core.Pagination;
using Common.Core.Result;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
namespace PokemonBattleAPI.Controllers
{
    [Route("api/v1/[controller]s")]
    public class PokemonSpecieController : Controller
    {
        private readonly IMediator _mediator;
        public PokemonSpecieController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ResultT<PokemonDetailDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ResultT<PokemonDetailDTO>>> GetById([FromRoute]  Guid id)
        {
            var query = new PokemonDetailQuery(id);
            var res = await _mediator.Send(query);
            return res.IsSuccess? Ok(res): NotFound(res.Error);
        }
        [HttpPost("list")]
        [ProducesResponseType(typeof(DataCollection<PokemonListDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<DataCollection<PokemonListDTO>>> List([FromBody] PokemonListQuery query)
        {
            var res = await _mediator.Send(query);
            return Ok(res);
        }
    }
}
