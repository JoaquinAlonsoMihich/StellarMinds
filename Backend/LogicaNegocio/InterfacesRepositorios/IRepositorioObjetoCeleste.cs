using LogicaNegocio.EntidadesNegocio;
using System.Collections.Generic;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioObjetoCeleste : IRepository<ObjetoCeleste>
    {
        // Devuelve todos los objetos celestes
        List<ObjetoCeleste> FindAll();

        // Busca un objeto celeste por id
        ObjetoCeleste FindById(int id);
    }
}