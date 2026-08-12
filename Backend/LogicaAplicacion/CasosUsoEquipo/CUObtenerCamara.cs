using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUObtenerCamara : ICUObtenerCamara
    {
        private IRepositorioEquipo _repo;

        public CUObtenerCamara(IRepositorioEquipo repo)
        {
            _repo = repo;
        }

        public DTOEditarCamara Ejecutar(int id)
        {
            Camara camara = _repo.FindCamaraById(id);
            return MapperEquipo.CamaraToDTOEditarCamara(camara);
        }
    }
}