using Common.Core.Base;
using Common.Core.Result;
using MediatR;
using System.Text.Json.Serialization;

namespace Application.Commands.Team.Rename
{
    public record TeamRenameCommand : IRequest<ResultT<BaseResponseDTO>>
    {
        // Llega en la ruta, no en el cuerpo
        [JsonIgnore]
        public Guid TeamId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
