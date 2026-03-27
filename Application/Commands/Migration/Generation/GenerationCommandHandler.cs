using Application.Proxies.Pokemon;
using Application.Repositories;
using Common.Core.Base;
using Domain.SpecieAggregate;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.Migration.Generation
{
    internal class GenerationCommandHandler : IRequestHandler<GenerationCommand,BaseResponseDTO>
    {
        private readonly IPokemonGenerationRepository _repository;

        private readonly IPokemonProxy _pokemonProxy;

        private readonly IPokemonListProxy _pokemonListProxy;
        public GenerationCommandHandler(IPokemonGenerationRepository repository,IPokemonProxy pokemonProxy, IPokemonListProxy pokemonListProxy = null)
        {
            _repository = repository;
            _pokemonProxy = pokemonProxy;
            _pokemonListProxy = pokemonListProxy;
        }

        public async Task<BaseResponseDTO> Handle(GenerationCommand request, CancellationToken cancellationToken)
        {
            BaseResponseDTO responseDTO = new BaseResponseDTO();
            var list = await _pokemonListProxy.GetGenerations();
            List<PokemonGeneration> add = new List<PokemonGeneration>();
            using (var transaction = await _repository.BeginTransactionAsync())
            {
                for (int i = 1; i <= list.count; i++)
                {
                    var generation = await _pokemonProxy.GetGeneration(i);
                    var generation_es = generation.names.First(x => x.language.name == "es").name ?? "";
                    var newGeneration = PokemonGeneration.Create(generation.id, generation.name,
                        generation_es, generation.main_region.name);
                    add.Add(newGeneration);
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
