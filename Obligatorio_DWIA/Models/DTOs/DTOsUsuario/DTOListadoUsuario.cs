namespace Obligatorio_DWIA.Models.DTOs.DTOsUsuario
{
    public class DTOListadoUsuario
    {
        // Id del usuario.
        public int Id { get; set; }

        // Nombre completo del usuario.
        public string NombreCompleto { get; set; }

        // Email del usuario.
        public string Email { get; set; }

        // Nombre de usuario utilizado para el login.
        public string NombreUsuario { get; set; }

        // Rol del usuario en formato texto.
        public string Rol { get; set; }
    }
}