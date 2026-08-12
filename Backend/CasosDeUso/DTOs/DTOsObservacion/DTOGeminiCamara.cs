namespace CasosDeUso.DTOs.DTOsObservacion
{
    public class DTOGeminiCamara
    {
        public string sensor { get; set; } = string.Empty;
        public string resolucion_px { get; set; } = string.Empty;
        public decimal pixel_size_um { get; set; }
    }
}