namespace CasosDeUso.DTOs.DTOsUsuario
{
    public class DTOListadoUsuario
    {
        // Id del usuario.
        public int Id { get; set; }

        // Nombre completo del usuario.
        public string NombreCompleto { get; set; }

        // Email del usuario.
        public string Email { get; set; }

        // Nombre de usuario usado para login.
        public string NombreUsuario { get; set; }

        // Rol del usuario en formato texto.
        public string Rol { get; set; }
    }
}