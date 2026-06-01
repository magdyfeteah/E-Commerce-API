using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ECommerce.Models.User;
using ECommerce.Requests.LoginRequest;
using ECommerce.Responses.TokenResponse;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Services.JwtService
{
    public class JwtService(IConfiguration configuration)
    {
    public TokenResponse GenerateTokenAsync(User user)
        {
            var jwtSetting = configuration.GetSection("JwtSettings");

            var issuer = jwtSetting["Issuer"];
            var audience = jwtSetting["Audience"];
            var key= jwtSetting["SecretKey"];
            var expires = DateTime.UtcNow.AddMinutes(int.Parse(jwtSetting["TokenExpirationInMinutes"]!));

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email , user.Email),
                new(ClaimTypes.Name , user.FullName),
                new(ClaimTypes.Role , user.Role)
            };
            var securityKey  = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));

            var credentials = new SigningCredentials(
            securityKey ,
            SecurityAlgorithms.HmacSha256);


        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims : claims,
            expires : expires,
            signingCredentials: credentials
        );

        return new TokenResponse
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            RefreshToken = Guid.NewGuid().ToString(),
            TimeExpires = expires
        };
        }

        
    }
}