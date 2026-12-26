using Application.Configurations;
using Application.Interfaces;
using Domain.UserAggregate;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Services
{
    public class TokenService : ITokenService
    {
        private readonly JwtConfig _jwtConfig;

        public TokenService(IOptions<JwtConfig> jwtConfig
         )
        {
            _jwtConfig = jwtConfig.Value;
        }
        public string GenerateRefreshToken() =>
            Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

        public string HashRefreshToken(string refreshToken) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));

        public DateTime GetRefreshTokenExpiration() =>
            DateTime.UtcNow.AddDays(_jwtConfig.RefreshTokenExpires);

        public string GenerateToken(ApplicationUser user, IList<string> roles)
        {
            int expiresHours = Convert.ToInt32(_jwtConfig.TokenExpires);
            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtConfig.TokenSecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            string Issuer = _jwtConfig.JwtIssuer;
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),       
                new Claim(ClaimTypes.Email,user.Email ?? ""),    
                new Claim(ClaimTypes.Name,user.UserName ?? ""),
                new Claim(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
            var token = new JwtSecurityToken(
            issuer: Issuer,
            audience: Issuer,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(expiresHours),
            signingCredentials: creds);
            var tokenHandler = new JwtSecurityTokenHandler();
            var createdToken = tokenHandler.WriteToken(token);
            return createdToken;
        }
    }
}
