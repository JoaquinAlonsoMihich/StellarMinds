using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUAltaOcular : ICUAltaOcular
    {
        private IRepositorioEquipo _repo;

        public CUAltaOcular(IRepositorioEquipo repo)
        {
            _repo = repo;
        }

        public int Ejecutar(DTOAltaOcular dto)
        {
            Ocular ocular = MapperEquipo.DTOAltaOcularToOcular(dto);
            _repo.Add(ocular);
            return ocular.Id;
        }
    }
}