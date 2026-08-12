using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.DTOs.DTOsEquipo
{
    public class DTOEditarEquipo
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int CantidadDisponible { get; set; }
    }
}
