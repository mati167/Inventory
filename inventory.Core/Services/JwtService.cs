using Inventory.Core.Entities.DAO;
using Inventory.Core.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Inventory.Core.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public (string Token, DateTime Expiration) GenerateToken(Administrator user)
        {
            var key = Environment.GetEnvironmentVariable("JWT_KEY")
                ?? _configuration["Security:Jwt:Key"];

            if (string.IsNullOrWhiteSpace(key) || Encoding.UTF8.GetByteCount(key) < 32)
            {
                throw new InvalidOperationException("JWT_KEY (o Security:Jwt:Key) no está configurada o tiene menos de 32 bytes.");
            }

            var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
                ?? _configuration["Security:Jwt:Issuer"]
                ?? "InventoryApi";

            var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
                ?? _configuration["Security:Jwt:Audience"]
                ?? "InventoryFront";

            var expirationRaw = Environment.GetEnvironmentVariable("JWT_EXPIRATION_MINUTES")
                ?? _configuration["Security:Jwt:ExpirationMinutes"];

            var expirationMinutes = int.TryParse(expirationRaw, out var minutes) && minutes > 0
                ? minutes
                : 60;

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var expiration = DateTime.UtcNow.AddMinutes(expirationMinutes);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiration,
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return (tokenString, expiration);
        }
    }
}
