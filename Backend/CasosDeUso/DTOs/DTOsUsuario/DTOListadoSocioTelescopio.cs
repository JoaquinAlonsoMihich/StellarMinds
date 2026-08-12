using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.DTOs.DTOsUsuario
{
    public class DTOListadoSocioTelescopio
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
    }
}
