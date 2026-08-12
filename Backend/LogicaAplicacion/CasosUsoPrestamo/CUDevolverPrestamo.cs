using CasosDeUso.InterfacesCasosDeUso.ICUPrestamos;
using ExcepcionesPropias;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;

namespace LogicaAplicacion.CasosUsoPrestamo
{
    public class CUDevolverPrestamo : ICUDevolverPrestamo
    {
        private IRepositorioPrestamo _repoPrestamo;

        public CUDevolverPrestamo(IRepositorioPrestamo repoPrestamo)
        {
            _repoPrestamo = repoPrestamo;
        }

        public void Ejecutar(int id)
        {
            if (id <= 0)
                throw new DatosInvalidosException("El id del préstamo no es correcto");

            Prestamo prestamo = _repoPrestamo.FindById(id);
            prestamo.Devolver();
            _repoPrestamo.Update(prestamo);
        }
    }
}