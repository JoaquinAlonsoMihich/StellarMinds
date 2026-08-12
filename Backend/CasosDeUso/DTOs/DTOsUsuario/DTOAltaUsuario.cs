using LogicaNegocio.Enums;

namespace CasosDeUso.DTOs.DTOsUsuario
{
    public class DTOAltaUsuario
    {
        public string NombreCompleto { get; set; }
        public string Calle { get; set; }
        public string NumeroPuerta { get; set; }
        public string Contrasenia { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string NombreUsuario { get; set; }
        public Rol Rol { get; set; }
    }
}