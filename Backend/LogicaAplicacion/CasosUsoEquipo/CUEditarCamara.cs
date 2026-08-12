using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using ExcepcionesPropias;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUEditarCamara : ICUEditarCamara
    {
        private IRepositorioEquipo _repo;

        public CUEditarCamara(IRepositorioEquipo repo)
        {
            _repo = repo;
        }

        public void Ejecutar(DTOEditarCamara dto)
        {
            if (dto == null)
                throw new DatosInvalidosException("Debe ingresar los datos de la cámara");

            if (dto.Id <= 0)
                throw new DatosInvalidosException("El id no es correcto");

            Camara camara = MapperEquipo.DTOEditarCamaraToCamara(dto);

            _repo.UpdateCamara(camara);
        }
    }
}