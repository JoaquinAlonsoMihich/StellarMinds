namespace CasosDeUso.DTOs.DTOsObjetoCeleste
{
    public class DTOListadoObjetoCeleste
    {
        // Id del objeto celeste
        public int Id { get; set; }

        // Nombre del objeto celeste
        public string Nombre { get; set; } = string.Empty;

        // Tipo del objeto celeste
        public string Tipo { get; set; } = string.Empty;

        // Magnitud aparente del OC
        public decimal MagnitudAparente { get; set; }
    }
}