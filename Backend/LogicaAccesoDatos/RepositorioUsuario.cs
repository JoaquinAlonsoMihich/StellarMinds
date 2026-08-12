using ExcepcionesPropias;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesRepositorios;
namespace LogicaAccesoDatos
{
    public class RepositorioUsuario : IRepositorioUsuario
    {

        private ObligatorioContexto _contexto;

        public RepositorioUsuario(ObligatorioContexto contexto)
        {
            _contexto = contexto;
        }

        //Metodo Add
        public void Add(Usuario u)
        {
            if (FindByUsername(u.NombreUsuario) != null) 
            {
                throw new ConflictException("Ya existe un usuario con ese nombre de usuario");
            }

            u.Validar();
            _contexto.Usuarios.Add(u);
            _contexto.SaveChanges();
        }

        //Metodo FindAll
        public List<Usuario> FindAll()
        {
            return _contexto.Usuarios.ToList();
        }

        //Metodo Buscar Mail y Contra
        public Usuario FindByUsuarioAndPassword(string usuario, string contrasenia)
        {
            return _contexto.Usuarios.Where(u => u.NombreUsuario == usuario && u.Contrasenia.Valor == contrasenia).SingleOrDefault();
        }

        // Buscar usuario por nombre de usuario
        public Usuario FindByUsername(string nombreUsuario)
        {
            return _contexto.Usuarios.Where(u => u.NombreUsuario == nombreUsuario).SingleOrDefault();

        }

        public List<Usuario> FindAllSocios()
        {
            return _contexto.Usuarios.Where(u => u.Rol == Rol.SOCIO)
                .ToList();
        }

        public Usuario FindById(int id)
        {
            if (id <= 0)
                throw new DatosInvalidosException("Usuario invalido");

            Usuario usuario = _contexto.Usuarios.Where(u => u.Id == id).SingleOrDefault();

            if (usuario == null)
                throw new NotFoundException("No se encontro el usuario");

            return usuario;
        }

        public List<Usuario> FindAllCoordinadores()
        {
            return _contexto.Usuarios.Where(u => u.Rol == Rol.COORDINADOR)
                .ToList();
        }
    }
}
