using Common.Core.Base;
using MediatR;
namespace Application.Queries.Generation.Combo
{
    public record GenerationComboQuery : IRequest<IEnumerable<ComboDTO>>
    {
    }
}
