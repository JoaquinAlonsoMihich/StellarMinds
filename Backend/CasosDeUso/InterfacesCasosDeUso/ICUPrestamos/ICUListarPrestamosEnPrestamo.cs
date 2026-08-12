using CasosDeUso.DTOs.DTOsPrestamo;
using System.Collections.Generic;

namespace CasosDeUso.InterfacesCasosDeUso.ICUPrestamos
{
    public interface ICUListarPrestamosEnPrestamo
    {
        IEnumerable<DTOListadoPrestamo> Ejecutar(int usuarioId);
    }
}