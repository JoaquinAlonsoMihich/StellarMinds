using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using ExcepcionesPropias;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUEditarOcular : ICUEditarOcular
    {
        private IRepositorioEquipo _repo;

        public CUEditarOcular(IRepositorioEquipo repo)
        {
            _repo = repo;
        }

        public void Ejecutar(DTOEditarOcular dto)
        {
            if (dto == null)
                throw new DatosInvalidosException("Debe ingresar los datos del ocular");

            if (dto.Id <= 0)
                throw new DatosInvalidosException("El id no es correcto");

            Ocular ocular = MapperEquipo.DTOEditarOcularToOcular(dto);

            _repo.UpdateOcular(ocular);
        }
    }
}