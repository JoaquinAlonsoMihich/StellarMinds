using CasosDeUso.DTOs.DTOsPrestamo;

namespace CasosDeUso.InterfacesCasosDeUso.ICUPrestamos
{
    public interface ICUObtenerPrestamo
    {
        DTOListadoPrestamo Ejecutar(int id);
    }
}