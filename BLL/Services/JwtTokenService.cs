using BLL.DTOs;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BLL.Services
{
    public class JwtTokenService(IConfiguration configuration)
    {
        public async Task<LoginResponceDTO> CreateTokenAsync(User user, List<string> roles)
        {
            var expiresAt = DateTime.UtcNow.AddMinutes(int.Parse(configuration["JWT:expiresMinutes"]));
            var claims = new List<Claim>()
        {
            new (JwtRegisteredClaimNames.Sub, user.Id),
            new (JwtRegisteredClaimNames.Name, user.UserName),
            new (JwtRegisteredClaimNames.Email, user.Email),
            new (JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:key"]));
            var credential = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["JWT:issuer"],
                audience: configuration["JWT:audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: credential);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            var responce = new LoginResponceDTO()
            {
                AccessToken = tokenString,
                AccessTokenExpiresAtUtc = expiresAt
            };

            return responce;
        }


        public async Task<string> CreateRefreshTokenAsync()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToHexString(randomNumber);
            }
        }

        public async Task<string> HashRefreshTokenAsync(string refreshToken)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(refreshToken));
                return Convert.ToHexString(hashedBytes);
            }
        }
    }
}
