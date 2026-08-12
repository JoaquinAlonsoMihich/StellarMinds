using CasosDeUso.DTOs.DTOsObservacion;

namespace CasosDeUso.InterfacesCasosDeUso.ICUObservaciones
{
    public interface ICUEvaluarObservacion
    {
        DTOResultadoEvaluacionObservacion Ejecutar(DTOAltaObservacion dto);
    }
}