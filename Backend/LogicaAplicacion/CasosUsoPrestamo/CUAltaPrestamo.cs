using CasosDeUso.DTOs.DTOsPrestamo;
using CasosDeUso.InterfacesCasosDeUso.ICUPrestamos;
using ExcepcionesPropias;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaAplicacion.CasosUsoPrestamo
{
    public class CUAltaPrestamo : ICUAltaPrestamo
    {
        private IRepositorioPrestamo _repoPrestamo;
        private IRepositorioEquipo _repoEquipo;

        public CUAltaPrestamo(
            IRepositorioPrestamo repoPrestamo,
            IRepositorioEquipo repoEquipo)
        {
            _repoPrestamo = repoPrestamo;
            _repoEquipo = repoEquipo;
        }

        public int Ejecutar(DTOAltaPrestamo dtoPrestamo)
        {
            if(dtoPrestamo == null)
            {
                throw new DatosInvalidosException("Ingrese los datos del prestamo");
            }

            if (dtoPrestamo.CoordinadorId <= 0)
            {
                throw new DatosInvalidosException("Coordinador invalido");
            }

            List<Equipo> equipos = new List<Equipo>();

            //1. Busco los ids
            foreach(int id in dtoPrestamo.EquiposIds)
            {
                Equipo equipo = _repoEquipo.FindById(id);
                equipos.Add(equipo);
            }

            //2. Llamo mapper y lo mando al add
            Prestamo prestamo = MapperPrestamo.DTOAltaPrestamoToPrestamo(dtoPrestamo, equipos);
            _repoPrestamo.Add(prestamo);

            return prestamo.Id;
        }
    }
}