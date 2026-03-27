using Application.Commands.User.Login;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.User.Register
{
    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator() {
            RuleFor(x => x.Username)
              .NotNull()
              .NotEmpty()
              .WithMessage("Usuario Requerido");
            RuleFor(x => x.FirstName)
              .NotNull()
              .NotEmpty()
              .WithMessage("Nombre Requerido");
            RuleFor(x => x.LastName)
              .NotNull()
              .NotEmpty()
              .WithMessage("Apellido Requerido");
            RuleFor(x => x.Email)
               .NotNull()
               .NotEmpty()
               .WithMessage("Correo Requerido")
               .EmailAddress()
               .WithMessage("Formato de Correo Invalido");
            RuleFor(x => x.Password)
                 .NotNull()
                 .NotEmpty()
                 .WithMessage("Contraseña Requerida")
                 .MinimumLength(6)
                 .WithMessage("Minimo Contraseña de 6 Caracteres")
                 .Matches("[A-Z]")
                 .WithMessage("Contraseña con una Mayuscula minimo")
                 .Matches("[a-z]")
                 .WithMessage("Contraseña con una Minuscula minimo")
                 .Matches("[0-9]")
                 .WithMessage("Contraseña con una numero minimo")
                 .Matches("[^a-zA-Z0-9]")
                 .WithMessage("Contraseña con una caracter especial minimo");

        }
    }
}
