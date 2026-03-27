using Application.Helper;
using Application.Proxies.Pokemon;
using Application.Proxies.Pokemon.DTO;
using Application.Repositories;
using Common.Core.Base;
using Domain.MoveAggregate;
using Domain.SpecieAggregate;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.Migration.PokemonTargetDamage
{
    internal class PokemonTargetDamageMigrationCommandHandler : IRequestHandler<PokemonTargetDamageMigrationCommand, BaseResponseDTO>
    {
        private readonly IMoveTargetRepository _repository;

        private readonly IPokemonProxy _pokemonProxy;

        private readonly IPokemonListProxy _pokemonListProxy;

        private readonly EnumHelper enumHelper = new();
        public PokemonTargetDamageMigrationCommandHandler(IMoveTargetRepository repository, IPokemonProxy pokemonProxy, IPokemonListProxy pokemonListProxy = null)
        {
            _repository = repository;
            _pokemonProxy = pokemonProxy;
            _pokemonListProxy = pokemonListProxy;
        }
        public async Task<BaseResponseDTO> Handle(PokemonTargetDamageMigrationCommand request, CancellationToken cancellationToken)
        {
            BaseResponseDTO responseDTO = new BaseResponseDTO();
            var list = await _pokemonListProxy.GetMoveTargets();
            List<MoveTarget> add = new List<MoveTarget>();
            using (var transaction = await _repository.BeginTransactionAsync())
            {
                for (int i = 1; i <= list.count-1; i++)
                {
                    var moveTarget = await _pokemonProxy.GetMoveTarget(i);
                    var description_es = moveTarget.descriptions.Any() ? moveTarget.descriptions.First(x => x.language.name == "en").description ?? "" : "Sin Descripción";
                    var newmoveTarget = MoveTarget.Create(moveTarget.id,moveTarget.name, description_es,enumHelper.GetTargetDamage(moveTarget.name));
                    add.Add(newmoveTarget);
                }
                await _repository.AddRangeAsync(add);
                await transaction.CommitAsync();
                responseDTO.Succeeded = true;
                responseDTO.Message = "Items creado";
                return responseDTO;
            }
        }
    }
}
