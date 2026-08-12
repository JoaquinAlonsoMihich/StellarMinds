using System;
using System.Collections.Generic;
using System.Text;
using LogicaNegocio.EntidadesNegocio;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioUsuario : IRepository<Usuario>
    {
        Usuario FindByUsername(string nombreUsuario);
        Usuario FindByUsuarioAndPassword(string usuario, string contrasenia);
        List<Usuario> FindAllSocios();
        Usuario FindById(int usuarioId);
        List<Usuario> FindAllCoordinadores();
    }
}