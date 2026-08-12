using CasosDeUso.DTOs.DTOsUsuario;
using CasosDeUso.InterfacesCasosDeUso.ICUUsuarios;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAplicacion.CasosUsoUsuario
{
    public class CUListarSocios : ICUListarSocios
    {
        private IRepositorioUsuario _repoUsuario;

        public CUListarSocios(IRepositorioUsuario repoUsuario)
        {
            _repoUsuario = repoUsuario;
        }

        public IEnumerable<DTOListadoUsuario> Ejecutar()
        {
            List<Usuario> socios = _repoUsuario.FindAllSocios().ToList();
            return MapperUsuario.ListUsuariosToListDTOListadoUsuario(socios);
        }
    }
}