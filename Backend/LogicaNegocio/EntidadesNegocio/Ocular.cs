using ExcepcionesPropias;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Ocular : Equipo
    {
        public decimal DiametroMm { get; set; }
        //public decimal AnguloVisionGrados { get; set; }
        public decimal CampoVisionGrados { get; set; }


        public override void Validar()
        {
            base.Validar();

            if (DiametroMm <= 0)
                throw new DatosInvalidosException("El diámetro debe ser mayor a 0");

            if (CampoVisionGrados <= 0)
                throw new DatosInvalidosException("El campo de visión debe ser mayor a 0");
        }
    }
}