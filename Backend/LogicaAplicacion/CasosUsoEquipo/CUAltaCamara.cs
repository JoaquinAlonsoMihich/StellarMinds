using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUAltaCamara : ICUAltaCamara
    {
        private IRepositorioEquipo _repo;

        public CUAltaCamara(IRepositorioEquipo repo)
        {
            _repo = repo;
        }

        public int Ejecutar(DTOAltaCamara dto)
        {
            Camara camara = MapperEquipo.DTOAltaCamaraToCamara(dto);
            _repo.Add(camara);
            
            return camara.Id;
        }
    }
}