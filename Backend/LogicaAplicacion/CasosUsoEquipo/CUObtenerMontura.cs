using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUObtenerMontura : ICUObtenerMontura
    {
        private IRepositorioEquipo _repo;

        public CUObtenerMontura(IRepositorioEquipo repo)
        {
            _repo = repo;
        }

        public DTOEditarMontura Ejecutar(int id)
        {
            Montura montura = _repo.FindMonturaById(id);
            return MapperEquipo.MonturaToDTOEditarMontura(montura);
        }
    }
}