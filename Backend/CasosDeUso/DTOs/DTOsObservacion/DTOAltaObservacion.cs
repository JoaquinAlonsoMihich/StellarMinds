using System;

namespace CasosDeUso.DTOs.DTOsObservacion
{
    public class DTOAltaObservacion
    {
        // Id del socio logueado
        public int UsuarioId { get; set; }

        // Id del prestamo que se usa para la observacion
        public int PrestamoId { get; set; }

        // Id del objeto a observar
        public int ObjetoCelesteId { get; set; }

        // Fecha vigente del prestamo (Validar vigencia)
        public DateTime FechaObservacion { get; set; }
    }
}