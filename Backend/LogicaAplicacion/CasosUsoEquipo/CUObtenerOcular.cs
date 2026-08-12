using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUObtenerOcular : ICUObtenerOcular
    {
        private IRepositorioEquipo _repo;

        public CUObtenerOcular(IRepositorioEquipo repo)
        {
            _repo = repo;
        }

        public DTOEditarOcular Ejecutar(int id)
        {
            Ocular ocular = _repo.FindOcularById(id);
            return MapperEquipo.OcularToDTOEditarOcular(ocular);
        }
    }
}