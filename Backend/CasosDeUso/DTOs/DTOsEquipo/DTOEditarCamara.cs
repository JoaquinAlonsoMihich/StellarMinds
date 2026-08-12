using LogicaNegocio.Enums;

namespace CasosDeUso.DTOs.DTOsEquipo
{
    public class DTOEditarCamara
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int CantidadDisponible { get; set; }

        public TipoSensor TipoSensor { get; set; }
        public string Resolucion { get; set; }
        public decimal TamanoPixelMicras { get; set; }
    }
}