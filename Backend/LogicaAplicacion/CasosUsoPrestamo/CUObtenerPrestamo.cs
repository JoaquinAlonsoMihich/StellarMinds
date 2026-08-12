using CasosDeUso.DTOs.DTOsPrestamo;
using CasosDeUso.InterfacesCasosDeUso.ICUPrestamos;
using ExcepcionesPropias;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;

namespace LogicaAplicacion.CasosUsoPrestamo
{
    public class CUObtenerPrestamo : ICUObtenerPrestamo
    {
        private IRepositorioPrestamo _repoPrestamo;

        public CUObtenerPrestamo(IRepositorioPrestamo repoPrestamo)
        {
            _repoPrestamo = repoPrestamo;
        }

        public DTOListadoPrestamo Ejecutar(int id)
        {
            if (id <= 0)
                throw new DatosInvalidosException("El préstamo no es válido");

            Prestamo prestamo = _repoPrestamo.FindById(id);
            DTOListadoPrestamo dto = MapperPrestamo.PrestamoToDTOListadoPrestamo(prestamo);

            return dto;
        }
    }
}