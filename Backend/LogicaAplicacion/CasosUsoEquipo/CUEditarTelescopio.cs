using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using ExcepcionesPropias;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUEditarTelescopio : ICUEditarTelescopio
    {
        private IRepositorioEquipo _repo;

        public CUEditarTelescopio(IRepositorioEquipo repo)
        {
            _repo = repo;
        }

        public void Ejecutar(DTOEditarTelescopio dto)
        {
            if (dto == null)
                throw new DatosInvalidosException("Debe ingresar los datos del telescopio");

            if (dto.Id <= 0)
                throw new DatosInvalidosException("Id incorrecto");

            Telescopio telescopio = MapperEquipo.DTOEditarTelescopioToTelescopio(dto);

            _repo.UpdateTelescopio(telescopio);
        }
    }
}