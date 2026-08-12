using System;

namespace Obligatorio_DWIA.Models.DTOs.DTOsEquipo
{
    public class DTOEditarTelescopio
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int CantidadDisponible { get; set; }

        public decimal AperturaMm { get; set; }
        public decimal RelacionFocal { get; set; }
        public decimal DistanciaFocalMm { get; set; }
        public decimal PesoKg { get; set; }
    }
}