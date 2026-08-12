using ExcepcionesPropias;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Telescopio : Equipo
    {
        public decimal AperturaMm { get; set; }
        public decimal RelacionFocal { get; set; }
        public decimal DistanciaFocalMm { get; set; }
        public decimal PesoKg { get; set; }

        public override void Validar()
        {
            base.Validar();

            if (AperturaMm <= 0)
                throw new DatosInvalidosException("La apertura debe ser mayor a cero");

            if (RelacionFocal <= 0)
                throw new DatosInvalidosException("La relación focal debe ser mayor a cero");

            if (DistanciaFocalMm <= 0)
                throw new DatosInvalidosException("La distancia focal debe ser mayor a cero");

            if (PesoKg <= 0)
                throw new DatosInvalidosException("El peso debe ser mayor a cero");
        }
    }
}
