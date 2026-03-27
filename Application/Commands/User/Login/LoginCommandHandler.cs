using Application.Interfaces;
using Common.Core.Result;
using Domain.UserAggregate;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.User.Login
{
    internal class LoginCommandHandler : IRequestHandler<LoginCommand, ResultT<TokenDTO>>
    {
        private readonly ITokenService tokenService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public LoginCommandHandler(ITokenService tokenService, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            this.tokenService = tokenService;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<ResultT<TokenDTO>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByNameAsync(request.Username);
            if (user == null)
                return ResultT<TokenDTO>.Failure(
                    ConfigurationErrors.Perzonalized("Usuario no existe"));
            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
            if (result.IsLockedOut)
                return ResultT<TokenDTO>.Failure(
                    ConfigurationErrors.Perzonalized("Cuenta bloqueada, intente mas tarde"));
            if (!result.Succeeded)
                return ResultT<TokenDTO>.Failure(
                    ConfigurationErrors.Perzonalized("credenciales invalidas"));
            var roles = await _userManager.GetRolesAsync(user);
            var token = tokenService.GenerateToken(user, roles);
            var dto = new TokenDTO()
            {
                Message="Usuario Logueado",
                Token=token
            };
            return ResultT<TokenDTO>.Success(dto);
        }
    }
}
