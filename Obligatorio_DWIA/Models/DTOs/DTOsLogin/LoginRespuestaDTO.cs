using System;
using System.Collections.Generic;
using System.Text;

namespace Obligatorio_DWIA.Models.DTOs.DTOsLogin
{
    public class LoginRespuestaDTO
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string NombreUsuario { get; set; }
        public string Rol { get; set; }
        public string Token { get; set; }
    }
}