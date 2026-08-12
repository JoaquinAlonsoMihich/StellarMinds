using System;

namespace Obligatorio_DWIA.Models.DTOs.DTOsObservacion
{
    public class DTOResultadoEvaluacionObservacion
    {
        public int UsuarioId { get; set; }
        public int PrestamoId { get; set; }
        public int ObjetoCelesteId { get; set; }
        public DateTime FechaObservacion { get; set; }
        public string Indicador { get; set; } = string.Empty;
        public string Detalle { get; set; } = string.Empty;
    }
}