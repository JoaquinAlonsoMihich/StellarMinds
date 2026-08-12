using CasosDeUso.DTOs.DTOsUsuario;
using CasosDeUso.InterfacesCasosDeUso.ICUUsuarios;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUsoUsuario
{
    public class CUListarCoordinadores : ICUListarCoordinadores
    {
        private IRepositorioUsuario _repoUsuario;

        public CUListarCoordinadores(IRepositorioUsuario repoUsuario)
        {
            _repoUsuario = repoUsuario;
        }

        public IEnumerable<DTOListadoUsuario> Ejecutar()
        {
            List<Usuario> coordinadores = _repoUsuario.FindAllCoordinadores();
            return MapperUsuario.ListUsuariosToListDTOListadoUsuario(coordinadores);
        }
    }
}