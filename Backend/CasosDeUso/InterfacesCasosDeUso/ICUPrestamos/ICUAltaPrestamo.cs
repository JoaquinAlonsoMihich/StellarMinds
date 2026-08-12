using CasosDeUso.DTOs.DTOsPrestamo;

namespace CasosDeUso.InterfacesCasosDeUso.ICUPrestamos
{
    public interface ICUAltaPrestamo
    {
        int Ejecutar(DTOAltaPrestamo dtoPrestamo);
    }
}