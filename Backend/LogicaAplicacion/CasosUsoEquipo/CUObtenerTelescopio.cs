using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUObtenerTelescopio : ICUObtenerTelescopio
    {
        private IRepositorioEquipo _repo;

        public CUObtenerTelescopio(IRepositorioEquipo repo)
        {
            _repo = repo;
        }

        public DTOEditarTelescopio Ejecutar(int id)
        {
            Telescopio telescopio = _repo.FindTelescopioById(id);
            return MapperEquipo.TelescopioToDTOEditarTelescopio(telescopio);
        }
    }
}