using System;
using System.Collections.Generic;
using System.Text;

namespace Obligatorio_DWIA.Models.DTOs.DTOsEquipo
{
    public class DTOAltaTelescopio
    {
        public string Marca { get; set; }

        public string Modelo { get; set; }

        public int CantidadDisponible { get; set; }


        // Telescopio
        public decimal AperturaMm { get; set; }

        public decimal RelacionFocal { get; set; }

        public decimal DistanciaFocalMm { get; set; }

        public decimal PesoKg { get; set; }

    }
}
