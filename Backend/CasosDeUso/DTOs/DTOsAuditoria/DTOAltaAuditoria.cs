using LogicaNegocio.Enums;

namespace CasosDeUso.DTOs.DTOsAuditoria
{
    public class DTOAltaAuditoria
    {
        public int PrestamoId { get; set; }
        public int UsuarioId { get; set; }
        public AccionAuditoria Accion { get; set; }
    }
}