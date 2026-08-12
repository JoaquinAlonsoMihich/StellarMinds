using Obligatorio_DWIA.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Obligatorio_DWIA.Models.DTOs.DTOsEquipo
{
    public class DTOAltaMontura
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int CantidadDisponible { get; set; }
        public TipoMontura TipoMontura { get; set; }
        public decimal CargaUtilKg { get; set; }
        public bool EsComputarizada { get; set; }
    }
}
