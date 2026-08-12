namespace Obligatorio_DWIA.Models.DTOs.DTOsEquipo
{
    public class DTOListadoEquipo
    {
        public int Id { get; set; }
        public string TipoEquipo { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int CantidadDisponible { get; set; }
    }
}