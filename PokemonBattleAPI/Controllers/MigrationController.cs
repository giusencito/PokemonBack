using Application.Commands.Migration;
using Application.Commands.Migration.Generation;
using Application.Commands.Migration.Move;
using Application.Commands.Migration.PokemonMove;
using Application.Commands.Migration.PokemonTargetDamage;
using Application.Commands.Migration.PokemonType;
using Application.Commands.Migration.Specie;
using Application.Commands.Migration.Type;
using Application.Commands.Migration.TypeDamage;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace PokemonBattleAPI.Controllers
{
    [Route("api/v1/[controller]")]
    public class MigrationController : Controller
    {
        private readonly IMediator _mediator;

        public MigrationController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }
        [HttpPost("RegisterGenerations")]
        [ProducesResponseType(typeof(MigrationResultDTO), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<MigrationResultDTO>> RegisterGenerations()
        {
            var command = new GenerationCommand();
            var res = await _mediator.Send(command);
            return Ok(res);
        }
        [HttpPost("RegisterMoveTargets")]
        [ProducesResponseType(typeof(MigrationResultDTO), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<MigrationResultDTO>> RegisterMoveTargets()
        {
            var command = new PokemonTargetDamageMigrationCommand();
            var res = await _mediator.Send(command);
            return Ok(res);
        }
        [HttpPost("RegisterTypes")]
        [ProducesResponseType(typeof(MigrationResultDTO), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<MigrationResultDTO>> RegisterTypes()
        {
            var command = new PokemonTypeMigrationCommand();
            var res = await _mediator.Send(command);
            return Ok(res);
        }
        [HttpPost("RegisterTypeDamages")]
        [ProducesResponseType(typeof(MigrationResultDTO), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<MigrationResultDTO>> RegisterTypeDamages()
        {
            var command = new TypeDamageMigrationCommand();
            var res = await _mediator.Send(command);
            return Ok(res);
        }
        [HttpPost("RegisterMoves")]
        [ProducesResponseType(typeof(MigrationResultDTO), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<MigrationResultDTO>> RegisterMoves([FromBody] MoveMigrationCommand command)
        {
            var res = await _mediator.Send(command);
            return Ok(res);
        }
        [HttpPost("RegisterSpecies")]
        [ProducesResponseType(typeof(MigrationResultDTO), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<MigrationResultDTO>> RegisterSpecies([FromBody] SpecieMigrationCommand command)
        {
            var res = await _mediator.Send(command);
            return Ok(res);
        }
        [HttpPost("RegisterPokemonTypes")]
        [ProducesResponseType(typeof(MigrationResultDTO), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<MigrationResultDTO>> RegisterPokemonTypes([FromBody] PokemonTypeRelationMigrationCommand command)
        {
            var res = await _mediator.Send(command);
            return Ok(res);
        }
        [HttpPost("RegisterPokemonMoves")]
        [ProducesResponseType(typeof(MigrationResultDTO), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<MigrationResultDTO>> RegisterPokemonMoves([FromBody] PokemonMoveMigrationCommand command)
        {
            var res = await _mediator.Send(command);
            return Ok(res);
        }
    }
}
