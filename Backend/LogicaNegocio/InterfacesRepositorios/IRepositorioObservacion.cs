using LogicaNegocio.EntidadesNegocio;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioObservacion : IRepository<Observacion>
    {
        // Va vacio porque ya tengo Add en IRepository
        List<Observacion> ObtenerObservacionesConObjetoCeleste();
    }
}