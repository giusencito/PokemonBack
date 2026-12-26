using Application.Queries.UserProfile;
using Common.Core.Result;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace PokemonBattleAPI.Controllers
{
    [Route("api/v1/[controller]s")]
    public class UserController : Controller
    {
        private readonly IMediator _mediator;
        public UserController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }
        [HttpGet("me")]
        [ProducesResponseType(typeof(ResultT<UserProfileDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ResultT<UserProfileDTO>>> Me()
        {
            var res = await _mediator.Send(new UserProfileQuery());
            return res.IsSuccess ? Ok(res) : NotFound(res.Error);
        }
    }
}
