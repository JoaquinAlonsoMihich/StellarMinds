using System;
using System.Collections.Generic;
using System.Text;
using CasosDeUso.DTOs.DTOsPrestamo;
using CasosDeUso.InterfacesCasosDeUso.ICUPrestamos;
using ExcepcionesPropias;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;


namespace LogicaAplicacion.CasosUsoPrestamo
{
    public class CUListarPrestamosSocioPorMesAnio:ICUListarPrestamosSocioPorMesAnio
    {
        private IRepositorioPrestamo _repoPrestamo;

        public CUListarPrestamosSocioPorMesAnio(IRepositorioPrestamo repoPrestamo)
        {
            _repoPrestamo = repoPrestamo;
        }

        public IEnumerable<DTOListadoPrestamoSocio> Ejecutar(int usuarioId, int mes, int anio)
        {
            if (usuarioId <= 0)
                throw new DatosInvalidosException("El socio no es valido");

            if (mes < 1 || mes > 12)
                throw new DatosInvalidosException("El mes debe estar entre 1 y 12");

            if (anio < 2000 || anio > DateTime.Today.Year + 1)
            {
                throw new DatosInvalidosException("El año debe estar entre 2000 y " + (DateTime.Today.Year + 1));
            }

            List<Prestamo> prestamos = _repoPrestamo.FindPrestamosPorSocioMesAnio(usuarioId, mes, anio);

            return MapperPrestamo.ListPrestamosToListDTOListadoPrestamoSocio(prestamos);
        }

    }
}
