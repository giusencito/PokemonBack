using FluentValidation;

namespace Application.Commands.Team.Rename
{
    public class TeamRenameCommandValidator : AbstractValidator<TeamRenameCommand>
    {
        public TeamRenameCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(30).WithMessage("Name cannot exceed 30 characters");
        }
    }
}
