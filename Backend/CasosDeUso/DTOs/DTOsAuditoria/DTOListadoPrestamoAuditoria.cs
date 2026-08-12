using System;

namespace CasosDeUso.DTOs.DTOsAuditoria
{
    public class DTOListadoPrestamoAuditoria
    {
        public int PrestamoId { get; set; }
        public int CoordinadorId { get; set; }
        public string NombreCoordinador { get; set; }
        public int CantidadAcciones { get; set; }
        public string UltimaAccion { get; set; }
        public DateTime FechaUltimaAccion { get; set; }
    }
}