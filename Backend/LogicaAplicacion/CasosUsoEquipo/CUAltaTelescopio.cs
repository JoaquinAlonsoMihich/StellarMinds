using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUAltaTelescopio : ICUAltaTelescopio
    {
        private IRepositorioEquipo _repo;

        public CUAltaTelescopio(IRepositorioEquipo repo)
        {
            _repo = repo;
        }

        public int Ejecutar(DTOAltaTelescopio dto)
        {
            Telescopio telescopio = MapperEquipo.DTOAltaTelescopioToTelescopio(dto);
            _repo.Add(telescopio);
            return telescopio.Id;
        }
    }
}