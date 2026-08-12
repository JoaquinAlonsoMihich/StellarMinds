using System;
using System.Collections.Generic;
using System.Text;
using ExcepcionesPropias;
using LogicaNegocio.Enums;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Camara : Equipo
    {
        public TipoSensor TipoSensor { get; set; }
        public string Resolucion { get; set; } 
        public decimal TamanoPixelMicras { get; set; }

        public override void Validar()
        {
            base.Validar();

            if (!Enum.IsDefined(typeof(TipoSensor), TipoSensor))
                throw new DatosInvalidosException("Tipo de sensor inválido");

            if (string.IsNullOrWhiteSpace(Resolucion))
                throw new DatosInvalidosException("Debe ingresar la resolución");

            if (TamanoPixelMicras <= 0)
                throw new DatosInvalidosException("El tamaño de pixel debe ser mayor a 0");
        }
    }
}
