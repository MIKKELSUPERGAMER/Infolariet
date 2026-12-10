using Infolariet.Domain.Entity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace Infolariet.API.Auth
{
    // JWT (se bugs.md B6): laver selve token'et når en admin logger ind
    public class TokenService
    {
        private readonly JwtSettings _settings;

        public TokenService(IOptions<JwtSettings> settings)
        {
            _settings = settings.Value;
        }

        public (string Token, DateTime ExpiresAtUtc) CreateToken(Admin admin)
        {
            DateTime expires = DateTime.UtcNow.AddHours(_settings.ExpiresHours);

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = _settings.Issuer,
                Audience = _settings.Audience,
                Expires = expires,
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, admin.ID.ToString()),
                    new Claim(JwtRegisteredClaimNames.UniqueName, admin.Username),
                    new Claim(ClaimTypes.Role, "Admin"),
                }),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key)),
                    SecurityAlgorithms.HmacSha256),
            };

            string token = new JsonWebTokenHandler().CreateToken(descriptor);
            return (token, expires);
        }
    }
}
