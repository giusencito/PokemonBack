using Application.Helper;
using Application.Proxies.Pokemon;
using Application.Repositories;
using Common.Core.Base;
using Domain.MoveAggregate;
using Domain.MoveAggregate.@enum;
using MediatR;
using MoveDom = Domain.MoveAggregate.Move;

namespace Application.Commands.Migration.Move
{
    internal class MoveMigrationCommandHandler : IRequestHandler<MoveMigrationCommand, BaseResponseDTO>
    {
        private readonly IMoveRepository _repository;

        private readonly IPokemonProxy _pokemonProxy;

        private readonly IMoveTargetRepository _movetargetRepository;

        private readonly ITypeRepository _typeRepository;

        private readonly IStatChangeRepository _statChangeRepository;

        private readonly EnumHelper enumHelper = new();

        public MoveMigrationCommandHandler(IMoveRepository moveRepository, IPokemonProxy pokemonProxy, 
            IMoveTargetRepository movetargetRepository, ITypeRepository typeRepository, IStatChangeRepository statChangeRepository)
        {
            _repository = moveRepository;
            _pokemonProxy = pokemonProxy;
            _movetargetRepository = movetargetRepository;
            _typeRepository = typeRepository;
            _statChangeRepository = statChangeRepository;
        }

        public async Task<BaseResponseDTO> Handle(MoveMigrationCommand request, CancellationToken cancellationToken)
        {
            BaseResponseDTO responseDTO = new BaseResponseDTO();
            List<MoveDom> add = new List<MoveDom>();
            List<StatChange> addStats = new List<StatChange>();
            using (var transaction = await _repository.BeginTransactionAsync())
            {
                for (int i = request.Skip; i <= request.Take; i++)
                {
                    var move = await _pokemonProxy.GetMoveBy(i);
                    var check = await _repository.GetEntityAsync(x => x.PokemonMoveId == move.id);
                    if (check != null)
                        continue;
                    Guid newId = Guid.NewGuid();
                    ClassDamage classDamage = enumHelper.GetClassDamage(move.damage_class.name);
                    MoveTarget moveTarget=await _movetargetRepository.GetEntityAsync(x => x.Name == move.target.name);
                    var type = await _typeRepository.GetEntityAsync(x => x.PokemonTypeName == move.type.name);
                    var names = move.names.Where(x => x.language.name == "es" || x.language.name == "en").ToList();
                    var selected = move.names.FirstOrDefault(x => x.language.name == "es")
                    ?? move.names.FirstOrDefault(x => x.language.name == "en")
                    ?? move.names.FirstOrDefault();
                    var finalName = selected?.name ?? move.name;
                    var newMove = MoveDom.Create(newId,move.id,move.name, finalName,
                        move.accuracy,move.power, Convert.ToByte(move.pp),move.priority ,
                        classDamage, moveTarget.Id,type.Id
                        );
                    if (move.stat_changes.Any())
                    {
                        foreach ( var change in move.stat_changes)
                        {
                           var stats = StatChange.Create(change.change, enumHelper.GetStat(change.stat.name),newId);
                            addStats.Add(stats);
                        }
                    }
                    add.Add(newMove);
                }
                await _repository.AddRangeAsync(add);
                await _statChangeRepository.AddRangeAsync(addStats);
                await transaction.CommitAsync();
                responseDTO.Succeeded = true;
                responseDTO.Message = "Items creado";
                return responseDTO;
            }
        }
    }
}
