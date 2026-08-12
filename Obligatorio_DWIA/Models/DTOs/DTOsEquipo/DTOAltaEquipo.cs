using Obligatorio_DWIA.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Obligatorio_DWIA.Models.DTOs.DTOsEquipo
{
    public class DTOAltaEquipo
    {
        public string TipoEquipo { get; set; }

        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int CantidadDisponible { get; set; }

        // Telescopio
        public decimal AperturaMm { get; set; }
        public decimal RelacionFocal { get; set; }
        public decimal DistanciaFocalMm { get; set; }
        public decimal PesoKg { get; set; }

        // Montura
        public TipoMontura TipoMontura { get; set; }
        public decimal CargaUtilKg { get; set; }
        public bool EsComputarizada { get; set; }

        // Cámara
        public TipoSensor TipoSensor { get; set; }
        public string Resolucion { get; set; }
        public decimal TamanoPixelMicras { get; set; }

        // Ocular
        public decimal DiametroMm { get; set; }
        public decimal CampoVisionGrados { get; set; }
    }
}
