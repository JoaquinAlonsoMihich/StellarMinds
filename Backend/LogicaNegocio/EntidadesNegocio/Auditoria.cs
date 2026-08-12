using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesDominio;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Auditoria
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public AccionAuditoria Accion { get; set; }
        public int PrestamoId { get; set; }
        public int UsuarioId { get; set; }

    }
}