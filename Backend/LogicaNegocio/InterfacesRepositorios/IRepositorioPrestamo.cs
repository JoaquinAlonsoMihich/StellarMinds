using LogicaNegocio.EntidadesNegocio;
using System.Collections.Generic;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioPrestamo : IRepository<Prestamo>
    {
        //Buscar por ID
        Prestamo FindById(int id);

        //Actualizar
        void Update(Prestamo prestamo);

        //Prestamos por socio
        List<Prestamo> FindPrestamosEnPrestamoPorSocio(int usuarioId);

        //Prestamos por socio con mes y anio
        List<Prestamo> FindPrestamosPorSocioMesAnio(int usuarioId, int mes, int anio);

        //Socios que sacaron telescopio
        List<Usuario> FindSociosPorTelescopio(int telescopioId);
    }
}