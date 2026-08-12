using CasosDeUso.DTOs.DTOsLogin;
using CasosDeUso.InterfacesCasosDeUso.ICULogin;
using ExcepcionesPropias;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;

namespace LogicaAplicacion.CasosUsoLogin
{
    public class CULogin : ICULogin
    {
        private IRepositorioUsuario _repoUsuario;

        public CULogin(IRepositorioUsuario repoUsuario)
        {
            _repoUsuario = repoUsuario;
        }

        public LoginRespuestaDTO Ejecutar(LoginDTO datos)
        {
            if (datos == null)
            {
                throw new DatosInvalidosException("Debe ingresar los datos");
            }

            Usuario usuario = _repoUsuario.FindByUsuarioAndPassword(datos.NombreUsuario, datos.Contrasenia);

            if (usuario == null)
            {
                return null;
            }

            LoginRespuestaDTO dto = MapperLogin.UsuarioToLoginRespuestaDTO(usuario);

            return dto;
        }
    }
}