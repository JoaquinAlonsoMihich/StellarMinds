namespace Obligatorio_DWIA.Models.DTOs.DTOsEquipo
{
    public class DTOEditarOcular
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int CantidadDisponible { get; set; }

        public decimal DiametroMm { get; set; }
        public decimal CampoVisionGrados { get; set; }
    }
}