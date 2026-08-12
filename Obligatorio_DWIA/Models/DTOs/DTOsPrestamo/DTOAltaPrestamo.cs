using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Obligatorio_DWIA.Models.DTOs.DTOsPrestamo
{
    public class DTOAltaPrestamo
    {
        [Required(ErrorMessage = "Debe ingresar fecha de inicio")]
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "Debe ingresar fecha de fin")]
        [DataType(DataType.Date)]
        public DateTime FechaFin { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un socio")]
        public int UsuarioId { get; set; }

        public int CoordinadorId { get; set; }

        public List<int> EquiposIds { get; set; } = new List<int>();
    }
}