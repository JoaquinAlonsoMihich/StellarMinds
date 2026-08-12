using LogicaNegocio.EntidadesNegocio;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioAuditoria : IRepository<Auditoria>
    {
        // Devuelve todas las auditorías.
        List<Auditoria> FindAll();

        // Devuelve las auditorías registradas para un préstamo.
        List<Auditoria> FindByPrestamo(int prestamoId);

        // Devuelve las auditorías realizadas por un usuario.
        List<Auditoria> FindByUsuario(int usuarioId);

        // Devuelve las auditorías realizadas por un coordinador.
        List<Auditoria> FindByCoordinador(int coordinadorId);
    }
}