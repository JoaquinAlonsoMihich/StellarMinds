using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUListarEquipos : ICUListarEquipos
    {
        private IRepositorioEquipo _repo;

        public CUListarEquipos(IRepositorioEquipo repo)
        {
            _repo = repo;
        }

        public IEnumerable<DTOListadoEquipo> Ejecutar()
        {
            List<Equipo> equipos = _repo.FindAll().ToList();

            return MapperEquipo.ListEquiposToListDTOListadoEquipo(equipos);
        }
    }
}