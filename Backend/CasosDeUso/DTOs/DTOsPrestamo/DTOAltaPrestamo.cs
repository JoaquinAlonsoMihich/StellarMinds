using System;
using System.Collections.Generic;

namespace CasosDeUso.DTOs.DTOsPrestamo
{
    public class DTOAltaPrestamo
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int UsuarioId { get; set; }
        public int CoordinadorId { get; set; }
        public List<int> EquiposIds { get; set; } = new List<int>();
    }
}