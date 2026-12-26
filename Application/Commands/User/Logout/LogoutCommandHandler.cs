using Application.Interfaces;
using Application.Repositories;
using Common.Core.Base;
using Common.Core.Result;
using MediatR;

namespace Application.Commands.User.Logout
{
    internal class LogoutCommandHandler : IRequestHandler<LogoutCommand, ResultT<BaseResponseDTO>>
    {
        private readonly ITokenService tokenService;

        private readonly IRefreshTokenRepository refreshTokenRepository;

        public LogoutCommandHandler(ITokenService tokenService, IRefreshTokenRepository refreshTokenRepository)
        {
            this.tokenService = tokenService;
            this.refreshTokenRepository = refreshTokenRepository;
        }

        public async Task<ResultT<BaseResponseDTO>> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            var hash = tokenService.HashRefreshToken(request.RefreshToken);
            var current = await refreshTokenRepository.GetEntityAsync(x => x.TokenHash == hash);
            // Si no existe, la sesión ya está cerrada: el resultado para el cliente es el mismo
            if (current != null)
                await refreshTokenRepository.RevokeSessionAsync(current.SessionId);
            return ResultT<BaseResponseDTO>.Success(new BaseResponseDTO { Succeeded = true, Message = "Sesion Cerrada" });
        }
    }
}
