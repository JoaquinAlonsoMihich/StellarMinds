using CasosDeUso.DTOs.DTOsLogin;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace WebAPI.Autenticacion
{
    public class ManejadorToken
    {
        private readonly byte[] _clave;

        public ManejadorToken(IConfiguration configuration)
        {
            string? jwtKey = configuration["Jwt:Key"];

            if (string.IsNullOrWhiteSpace(jwtKey))
            {
                throw new InvalidOperationException(
                    "No se configuró Jwt:Key. Use User Secrets o una variable de entorno para definirla.");
            }

            _clave = Encoding.UTF8.GetBytes(jwtKey);
        }

        public string CrearToken(LoginRespuestaDTO dtoUsuario)
        {
            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();

            SecurityTokenDescriptor tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Email, dtoUsuario.NombreUsuario),
                    new Claim(ClaimTypes.Role, dtoUsuario.Rol)
                }),
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(_clave),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
