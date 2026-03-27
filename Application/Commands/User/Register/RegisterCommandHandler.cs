using Common.Core.Base;
using Common.Core.Result;
using Domain.UserAggregate;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.User.Register
{
    internal class RegisterCommandHandler : IRequestHandler<RegisterCommand, ResultT<BaseResponseDTO>>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public RegisterCommandHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<ResultT<BaseResponseDTO>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            int user = await _userManager.Users.CountAsync(x => x.Email == request.Email || request.Username == x.UserName);
            if (user != 0) {
                return ResultT<BaseResponseDTO>.Failure(
                   ConfigurationErrors.Perzonalized("credenciales ya existentes"));
            }
            ApplicationUser objCreate = new ApplicationUser()
            {
                Email = request.Email,
                UserName = request.Username,
                FirstName = request.FirstName,
                LastName = request.LastName,
            };
            var objReturn = await _userManager.CreateAsync(objCreate, request.Password);
            if (!objReturn.Succeeded)
            {
                var errors = objReturn.Errors.Select(x => x.Description);
                var concat = string.Concat(errors);
                return ResultT<BaseResponseDTO>.Failure(
                 ConfigurationErrors.Perzonalized(concat));
            }
            BaseResponseDTO responseDTO = new BaseResponseDTO();
            responseDTO.Message = "Usuario Creado";
            return ResultT<BaseResponseDTO>.Success(responseDTO);
        }
    }
}
