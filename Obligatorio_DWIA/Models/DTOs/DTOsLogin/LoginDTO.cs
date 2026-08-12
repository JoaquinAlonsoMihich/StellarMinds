using System.ComponentModel.DataAnnotations;

namespace Obligatorio_DWIA.Models.DTOs.DTOsLogin
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "Debe ingresar nombre de usuario")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "Debe ingresar contraseña")]
        public string Contrasenia { get; set; }
    }
}