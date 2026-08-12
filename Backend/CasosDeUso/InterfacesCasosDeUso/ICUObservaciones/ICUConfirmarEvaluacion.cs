using CasosDeUso.DTOs.DTOsObservacion;

namespace CasosDeUso.InterfacesCasosDeUso.ICUObservaciones
{
    public interface ICUConfirmarObservacion
    {
        int Ejecutar(DTOConfirmarObservacion dto);
    }
}