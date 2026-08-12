using CasosDeUso.DTOs.DTOsUsuario;
using ExcepcionesPropias;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.ValueObjects;

namespace LogicaAplicacion.Mappers
{
    public class MapperUsuario
    {
        public static Usuario DTOUsuarioToUsuario(DTOAltaUsuario dtoUsuario)
        {
            if (dtoUsuario == null)
                throw new DatosInvalidosException("Datos incorrectos");

            if (string.IsNullOrWhiteSpace(dtoUsuario.Contrasenia))
                throw new DatosInvalidosException("Debe ingresar una contraseña");

            return new Usuario
            {
                NombreCompleto = dtoUsuario.NombreCompleto,
                Telefono = dtoUsuario.Telefono,
                Email = new EmailVO(dtoUsuario.Email),
                NombreUsuario = dtoUsuario.NombreUsuario,
                Contrasenia = new ContraseniaVO(dtoUsuario.Contrasenia),
                Rol = dtoUsuario.Rol,
                Direccion = new Direccion
                {
                    Calle = dtoUsuario.Calle,
                    NumeroPuerta = dtoUsuario.NumeroPuerta
                }
            };
        }

        public static DTOListadoUsuario UsuarioToDTOListadoUsuario(Usuario usuario)
        {
            // Se convierte un usuario de dominio a un DTO simple para mostrar en listados/selects.
            DTOListadoUsuario dto = new DTOListadoUsuario()
            {
                Id = usuario.Id,
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email.Valor,
                NombreUsuario = usuario.NombreUsuario,
                Rol = usuario.Rol.ToString()
            };

            return dto;
        }

        public static IEnumerable<DTOListadoUsuario> ListUsuariosToListDTOListadoUsuario(List<Usuario> usuarios)
        {
            List<DTOListadoUsuario> dtos = usuarios
                .Select(u => UsuarioToDTOListadoUsuario(u))
                .ToList();

            return dtos;
        }

        public static DTOListadoSocioTelescopio UsuarioToDTOListadoSocioTelescopio(Usuario usuario)
        {
            DTOListadoSocioTelescopio dto = new DTOListadoSocioTelescopio()
            {
                Id = usuario.Id,
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email.Valor,
                Telefono = usuario.Telefono,
            };

            return dto;
        }

        public static IEnumerable<DTOListadoSocioTelescopio> ListUsuariosToDTOListadoSocioTelescopio(List<Usuario> usuarios)
        {
            List<DTOListadoSocioTelescopio> dtos = new List<DTOListadoSocioTelescopio>();

            foreach(Usuario u in usuarios)
            {
                dtos.Add(UsuarioToDTOListadoSocioTelescopio(u));
            }

            return dtos;
        }
    }
}