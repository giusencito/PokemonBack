using Application.Commands.Team.Create;
using Application.Commands.User.Login;
using Application.Commands.User.Logout;
using Application.Commands.User.Refresh;
using Application.Commands.User.Register;
using Common.Core.Base;
using Common.Core.Result;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace PokemonBattleAPI.Controllers
{
    [Route("api/v1/[controller]")]

    public class AuthController : Controller
    {
        private readonly IMediator _mediator;
        public AuthController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }
        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType(typeof(ResultT<TokenDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ResultT<TokenDTO>>> Login([FromBody] LoginCommand command)
        {
            var res = await _mediator.Send(command);
            return res.IsSuccess ? Ok(res) : BadRequest(res.Error);
        }
        // Anónimos: se usan cuando el token de acceso ya puede haber caducado
        [AllowAnonymous]
        [HttpPost("refresh")]
        [ProducesResponseType(typeof(ResultT<TokenDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ResultT<TokenDTO>>> Refresh([FromBody] RefreshCommand command)
        {
            var res = await _mediator.Send(command ?? new RefreshCommand());
            return res.IsSuccess ? Ok(res) : Unauthorized(res.Error);
        }
        [AllowAnonymous]
        [HttpPost("logout")]
        [ProducesResponseType(typeof(ResultT<BaseResponseDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ResultT<BaseResponseDTO>>> Logout([FromBody] LogoutCommand command)
        {
            var res = await _mediator.Send(command ?? new LogoutCommand());
            return res.IsSuccess ? Ok(res) : BadRequest(res.Error);
        }
        [AllowAnonymous]
        [HttpPost("register")]
        [ProducesResponseType(typeof(ResultT<BaseResponseDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ResultT<BaseResponseDTO>>> Register([FromBody] RegisterCommand command)
        {
            var res = await _mediator.Send(command);
            return res.IsSuccess ? Ok(res) : BadRequest(res.Error);
        }
    }
}
