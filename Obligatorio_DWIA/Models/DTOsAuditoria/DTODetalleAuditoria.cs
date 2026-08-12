using System;

namespace Obligatorio_DWIA.Models.DTOs.DTOsAuditoria
{
    public class DTODetalleAuditoria
    {
        public int Id { get; set; }
        public int PrestamoId { get; set; }
        public DateTime Fecha { get; set; }
        public int UsuarioId { get; set; }
        public string NombreUsuario { get; set; }
        public string Accion { get; set; }
    }
}