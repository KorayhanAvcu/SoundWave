using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SoundWave.Business.Settings;
using SoundWave.Dto.Auth;
using SoundWave.Entity.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SoundWave.Business.Services.TokenServices
{
    public class TokenService(IOptions<JwtSettings> options) : ITokenService
    {
        private readonly JwtSettings _settings = options.Value;

        public TokenResponseDto CreateToken(AppUser user, IEnumerable<string> roles)
        {
            // 1. Token'ın içine yazılacak bilgiler
            List<Claim> claims =
            [
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName!),
                new(ClaimTypes.Email, user.Email!)
            ];

            // Her rol için ayrı bir claim (örn. Admin + Diamond)
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            // 2. Gizli anahtarla imza bilgisi
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 3. Token'ı oluştur
            var expiration = DateTime.UtcNow.AddMinutes(_settings.ExpireMinutes);
            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: expiration,
                signingCredentials: credentials);

            // 4. Metne çevirip döndür
            return new TokenResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Expiration = expiration
            };
        }
    }
}
