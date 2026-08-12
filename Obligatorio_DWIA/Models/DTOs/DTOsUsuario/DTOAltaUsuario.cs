using Obligatorio_DWIA.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Obligatorio_DWIA.Models.DTOs.DTOsUsuario
{
    public class DTOAltaUsuario
    {
        [Required(ErrorMessage = "Debe ingresar nombre completo")]
        [StringLength(100, ErrorMessage = "El nombre completo no puede superar los 100 caracteres")]
        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "Debe ingresar calle")]
        [StringLength(100, ErrorMessage = "La calle no puede superar los 100 caracteres")]
        public string Calle { get; set; }

        [Required(ErrorMessage = "Debe ingresar numero de puerta")]
        [StringLength(5, ErrorMessage = "El numero de puerta no puede superar los 5 caracteres")]
        public string NumeroPuerta { get; set; }

        [Required(ErrorMessage = "Debe ingresar contraseña")]
        [StringLength(50, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 50 caracteres")]
        public string Contrasenia { get; set; }

        [Required(ErrorMessage = "Debe ingresar telefono")]
        [StringLength(30, ErrorMessage = "El telefono no puede superar los 30 caracteres")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "Debe ingresar email")]
        [EmailAddress(ErrorMessage = "El email no tiene un formato valido")]
        [StringLength(100, ErrorMessage = "El email no puede superar los 100 caracteres")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Debe ingresar nombre de usuario")]
        [StringLength(50, ErrorMessage = "El nombre de usuario no puede superar los 50 caracteres")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un rol")]
        public Rol Rol { get; set; }
    }
}