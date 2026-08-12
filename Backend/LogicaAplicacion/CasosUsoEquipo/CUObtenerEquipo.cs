using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using ExcepcionesPropias;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUObtenerEquipo : ICUObtenerEquipo
    {
        private IRepositorioEquipo _repo;

        public CUObtenerEquipo(IRepositorioEquipo repo)
        {
            _repo = repo;
        }

        public DTOListadoEquipo Ejecutar(int id)
        {
            if (id <= 0)
                throw new DatosInvalidosException("El id no es correcto");

            Equipo equipo = _repo.FindById(id);

            return Mappers.MapperEquipo.EquipoToDTOListadoEquipo(equipo);
        }
    }
}