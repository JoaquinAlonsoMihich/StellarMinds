using LogicaNegocio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.DTOs.DTOsEquipo
{
    public class DTOAltaCamara
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int CantidadDisponible { get; set; }
        public TipoSensor TipoSensor { get; set; }
        public string Resolucion { get; set; }
        public decimal TamanoPixelMicras { get; set; }
    }
}
