using Common.Core.Base;

namespace Application.Commands.Migration
{
    public record MigrationResultDTO : BaseResponseDTO
    {
        /// <summary>Ids de PokeAPI guardados en esta ejecución.</summary>
        public int Created { get; set; }

        /// <summary>Ids que ya estaban guardados.</summary>
        public int Skipped { get; set; }

        public List<MigrationFailureDTO> Failures { get; set; } = new List<MigrationFailureDTO>();
    }

    public record MigrationFailureDTO(int Id, string Reason);
}
