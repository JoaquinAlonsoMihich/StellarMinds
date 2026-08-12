using CasosDeUso.DTOs.DTOsObservacion;

namespace CasosDeUso.InterfacesServicios
{
    public interface IServicioGeminiObservacion
    {
        DTOResultadoGeminiObservacion EvaluarAstrofotografia(DTOConsultaGeminiAstrofotografia dto);
        DTOResultadoGeminiObservacion EvaluarVisual(DTOConsultaGeminiVisual dto);
    }
}