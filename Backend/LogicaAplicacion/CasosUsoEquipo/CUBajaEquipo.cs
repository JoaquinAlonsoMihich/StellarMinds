using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using ExcepcionesPropias;
using LogicaNegocio.InterfacesRepositorios;
using System;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUBajaEquipo : ICUBajaEquipo
    {
        private IRepositorioEquipo _repo;

        public CUBajaEquipo(IRepositorioEquipo repo)
        {
            _repo = repo;
        }

        public void Ejecutar(int id)
        {
            if (id <= 0)
            {
                throw new DatosInvalidosException("El id no es valido");
            }

            if (_repo.EstaEnPrestamo(id))
            {
                throw new ConflictException("El equipo esta en prestamo");
            }

            _repo.Remove(id);
        }
    }
}