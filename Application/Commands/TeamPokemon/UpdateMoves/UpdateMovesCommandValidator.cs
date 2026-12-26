using FluentValidation;

namespace Application.Commands.TeamPokemon.UpdateMoves
{
    public class UpdateMovesCommandValidator : AbstractValidator<UpdateMovesCommand>
    {
        public UpdateMovesCommandValidator()
        {
            RuleFor(x => x.MoveIds)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("MoveIds is required")
                .Must(x => x.Count <= 4).WithMessage("A pokemon cannot have more than 4 moves")
                .Must(x => x.Distinct().Count() == x.Count).WithMessage("A pokemon cannot have duplicate moves");
        }
    }
}
