using Obligatorio_DWIA.Models.Enums;

namespace Obligatorio_DWIA.Models.DTOs.DTOsEquipo
{
    public class DTOEditarMontura
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int CantidadDisponible { get; set; }

        public TipoMontura TipoMontura { get; set; }
        public decimal CargaUtilKg { get; set; }
        public bool EsComputarizada { get; set; }
    }
}