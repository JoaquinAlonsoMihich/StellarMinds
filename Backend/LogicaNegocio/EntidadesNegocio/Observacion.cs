using ExcepcionesPropias;
using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesDominio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Observacion : IValidable
    {
        public int Id { get; set; }
        public DateTime FechaObservacion { get; set; }
        public int PrestamoId { get; set; }
        public Prestamo Prestamo { get; set; } = null!;
        public int ObjetoCelesteId { get; set; }
        public ObjetoCeleste ObjetoCeleste { get; set; } = null!;
        public IndicadorAdecuacion Indicador { get; set; }
        public string Detalle { get; set; } = string.Empty;

        public void Validar()
        {
            if (FechaObservacion == DateTime.MinValue)
                throw new DatosInvalidosException("Debe ingresar fecha de observacion");

            if (PrestamoId <= 0)
                throw new DatosInvalidosException("Debe seleccionar un prestamo");

            if (ObjetoCelesteId <= 0)
                throw new DatosInvalidosException("Debe seleccionar un objeto celeste");

            if (!Enum.IsDefined(typeof(IndicadorAdecuacion), Indicador))
                throw new DatosInvalidosException("Indicador de adecuación inválido");

            if (Detalle == null)
                Detalle = "";

            if (Detalle.Length > 300)
                throw new DatosInvalidosException("El detalle no puede superar los 300 caracteres");
        }

    }

}

    



