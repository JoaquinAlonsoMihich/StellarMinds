using CasosDeUso.DTOs.DTOsUsuario;
using CasosDeUso.InterfacesCasosDeUso.ICUUsuarios;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.CasosUsoUsuario
{
    public class CUAltaUsuario : ICUAltaUsuario
    {

        private IRepositorioUsuario RepoUsuario { get; set; }

        public CUAltaUsuario(IRepositorioUsuario repoUsuario)
        {
            RepoUsuario = repoUsuario;
        }

        public int Ejecutar(DTOAltaUsuario dtoUsuario)
        {
            Usuario usuario = MapperUsuario.DTOUsuarioToUsuario(dtoUsuario);
            RepoUsuario.Add(usuario);
            return usuario.Id;
        }

        
    }
}
