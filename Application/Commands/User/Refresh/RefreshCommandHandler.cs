using Application.Commands.User.Login;
using Application.Interfaces;
using Application.Repositories;
using Common.Core.Result;
using Domain.UserAggregate;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Commands.User.Refresh
{
    internal class RefreshCommandHandler : IRequestHandler<RefreshCommand, ResultT<TokenDTO>>
    {
        private readonly ITokenService tokenService;

        private readonly IRefreshTokenRepository refreshTokenRepository;

        private readonly UserManager<ApplicationUser> _userManager;

        public RefreshCommandHandler(ITokenService tokenService, IRefreshTokenRepository refreshTokenRepository, UserManager<ApplicationUser> userManager)
        {
            this.tokenService = tokenService;
            this.refreshTokenRepository = refreshTokenRepository;
            _userManager = userManager;
        }

        // Misma respuesta en todos los casos, para no revelar por qué se rechaza
        private static ResultT<TokenDTO> InvalidSession() =>
            ResultT<TokenDTO>.Failure(ConfigurationErrors.Unauthorized("Sesion invalida o expirada"));

        public async Task<ResultT<TokenDTO>> Handle(RefreshCommand request, CancellationToken cancellationToken)
        {
            var hash = tokenService.HashRefreshToken(request.RefreshToken);
            var current = await refreshTokenRepository.GetEntityAsync(x => x.TokenHash == hash);
            if (current == null || current.ExpiresAt <= DateTime.UtcNow)
                return InvalidSession();

            var user = await _userManager.FindByIdAsync(current.IdentityUserId);
            if (user == null)
                return InvalidSession();
            var roles = await _userManager.GetRolesAsync(user);

            using (var transaction = await refreshTokenRepository.BeginTransactionAsync())
            {
                if (!await refreshTokenRepository.TryRevokeAsync(current.Id))
                {
                    // Un token ya usado puede ser robado: se cierra la sesión completa
                    await refreshTokenRepository.RevokeSessionAsync(current.SessionId);
                    await transaction.CommitAsync();
                    return InvalidSession();
                }
                var refreshToken = tokenService.GenerateRefreshToken();
                await refreshTokenRepository.AddAsync(RefreshToken.Create(user.Id, current.SessionId,
                    tokenService.HashRefreshToken(refreshToken), tokenService.GetRefreshTokenExpiration()));
                await transaction.CommitAsync();

                return ResultT<TokenDTO>.Success(new TokenDTO()
                {
                    Message = "Sesion Renovada",
                    Token = tokenService.GenerateToken(user, roles),
                    RefreshToken = refreshToken
                });
            }
        }
    }
}
