using System;
using System.ComponentModel.DataAnnotations;

namespace Obligatorio_DWIA.Models.DTOs.DTOsObservacion
{
    public class DTOAltaObservacion
    {
        public int UsuarioId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un prestamo")]
        public int PrestamoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un objeto celeste")]
        public int ObjetoCelesteId { get; set; }

        [Required(ErrorMessage = "Debe ingresar fecha de observacion")]
        [DataType(DataType.DateTime)]
        public DateTime FechaObservacion { get; set; }
    }
}