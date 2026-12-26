using Common.Core.Base;
using Common.Core.Result;
using MediatR;
using System.Text.Json.Serialization;

namespace Application.Commands.TeamPokemon.UpdateMoves
{
    public record UpdateMovesCommand : IRequest<ResultT<BaseResponseDTO>>
    {
        // TeamId y Order llegan en la ruta, no en el cuerpo
        [JsonIgnore]
        public Guid TeamId { get; set; }
        [JsonIgnore]
        public byte Order { get; set; }
        /// <summary>De 1 a 4 movimientos, en el orden en que se mostrarán</summary>
        public List<Guid> MoveIds { get; set; } = new List<Guid>();
    }
}
