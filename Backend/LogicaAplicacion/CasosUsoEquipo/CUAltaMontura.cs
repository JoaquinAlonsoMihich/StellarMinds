using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUAltaMontura : ICUAltaMontura
    {
        private IRepositorioEquipo _repo;

        public CUAltaMontura(IRepositorioEquipo repo)
        {
            _repo = repo;
        }

        public int Ejecutar(DTOAltaMontura dto)
        {
            Montura montura = MapperEquipo.DTOAltaMonturaToMontura(dto);
            _repo.Add(montura);
            return montura.Id;
        }
    }
}