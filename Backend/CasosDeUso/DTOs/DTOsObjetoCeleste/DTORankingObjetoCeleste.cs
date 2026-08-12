using LogicaNegocio.Enums;

namespace CasosDeUso.DTOs.DTOsObjetoCeleste
{
    public class DTORankingObjetoCeleste
    {
        public string Nombre { get; set; } = string.Empty;

        public string Tipo { get; set; } = string.Empty;

        public int CantidadObservaciones { get; set; }
    }
}