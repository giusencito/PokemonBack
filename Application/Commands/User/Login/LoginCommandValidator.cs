using Application.Commands.TeamPokemon.Selection;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.User.Login
{
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator() {
            RuleFor(x => x.Username)
              .NotEmpty().WithMessage("Usuario Requerido");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Contraseña Requerida");
        }
    }
}
