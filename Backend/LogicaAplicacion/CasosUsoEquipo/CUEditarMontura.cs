using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using ExcepcionesPropias;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUEditarMontura : ICUEditarMontura
    {
        private IRepositorioEquipo _repo;

        public CUEditarMontura(IRepositorioEquipo repo)
        {
            _repo = repo;
        }

        public void Ejecutar(DTOEditarMontura dto)
        {
            if (dto == null)
                throw new DatosInvalidosException("Debe ingresar los datos de la montura");

            if (dto.Id <= 0)
                throw new DatosInvalidosException("El id no es correcto");

            Montura montura = MapperEquipo.DTOEditarMonturaToMontura(dto);

            _repo.UpdateMontura(montura);
        }
    }
}