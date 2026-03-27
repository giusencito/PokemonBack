using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.TeamPokemon.Selection
{
    internal class SelectionPokemonCommandValidator : AbstractValidator<SelectionPokemonCommand>
    {
        public SelectionPokemonCommandValidator()
        {
            RuleFor(x => x.TeamId)
                .NotEmpty().WithMessage("TeamId is required");

            RuleFor(x => x.Pokemons)
                .NotEmpty().WithMessage("Pokemons list is required")
                .Must(p => p.Count == 6).WithMessage("Team needs 6 pokemon");

            RuleForEach(x => x.Pokemons)
                .ChildRules(pokemon =>
                {
                    pokemon.RuleFor(x => x.Id)
                        .NotEmpty().WithMessage("PokemonId is required");

                    pokemon.RuleFor(x => x.Order).InclusiveBetween((byte)1, (byte)6)
                   .WithMessage("Order must be between 1 and 6");
                });

            RuleFor(x => x.Pokemons)
                .Must(p => p.Select(x => x.Id).Distinct().Count() == p.Count)
                .WithMessage("Team cannot have duplicate pokemons");

            RuleFor(x => x.Pokemons)
                .Must(p => p.Select(x => x.Order).Distinct().Count() == p.Count)
                .WithMessage("Team cannot have duplicate orders");
        }
    }
}
