using CasosDeUso.DTOs.DTOsPrestamo;
using CasosDeUso.InterfacesCasosDeUso.ICUPrestamos;
using ExcepcionesPropias;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;


namespace LogicaAplicacion.CasosUsoPrestamo
{
    public class CUListarPrestamosEnPrestamo : ICUListarPrestamosEnPrestamo
    {
        private IRepositorioPrestamo _repoPrestamo;

        public CUListarPrestamosEnPrestamo(IRepositorioPrestamo repoPrestamo)
        {
            _repoPrestamo = repoPrestamo;
        }

        public IEnumerable<DTOListadoPrestamo> Ejecutar(int usuarioId)
        {
            if (usuarioId <= 0)
            {
                throw new DatosInvalidosException("Debe seleccionar un socio");
            }

            List<Prestamo> prestamos = _repoPrestamo.FindPrestamosEnPrestamoPorSocio(usuarioId);

            return MapperPrestamo.ListPrestamosToListDTOListadoPrestamo(prestamos);
        }
    }
}