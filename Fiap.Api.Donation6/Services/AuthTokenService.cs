using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Fiap.Api.Donation6.Services
{
    public class AuthTokenService(IConfiguration configuration)
    {

        private readonly IConfiguration _configuration = configuration;


        public string GenerateToken(string email, int id, string roles)
        {

            // claims - Dados Reivindicados
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub,id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(ClaimTypes.Role, roles),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            // key
            var key = new SymmetricSecurityKey( Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ));


            // credenciais
            var credencials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


            // token
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                expires: DateTime.Now.AddMinutes(5),
                claims: claims,
                signingCredentials: credencials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}
