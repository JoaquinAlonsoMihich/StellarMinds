using System;

namespace Obligatorio_DWIA.Models.DTOs.DTOsPrestamo
{
    public class DTOListadoPrestamo
    {
        public int Id { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Estado { get; set; }
        public string NombreSocio { get; set; }
        public string Equipos { get; set; }
    }
}