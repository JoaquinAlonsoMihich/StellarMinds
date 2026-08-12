using CasosDeUso.DTOs.DTOsLogin;
using ExcepcionesPropias;
using LogicaNegocio.EntidadesNegocio;
using System;

namespace LogicaAplicacion.Mappers
{
    public class MapperLogin
    {
        public static LoginRespuestaDTO UsuarioToLoginRespuestaDTO(Usuario usuario)
        {
            if (usuario == null)
            {
                throw new DatosInvalidosException("Usuario invalido");
            }

            LoginRespuestaDTO dto = new LoginRespuestaDTO()
            {
                Id = usuario.Id,
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email.Valor,
                NombreUsuario = usuario.NombreUsuario,
                Rol = usuario.ObtenerRol()
            };

            return dto;
        }
    }
}