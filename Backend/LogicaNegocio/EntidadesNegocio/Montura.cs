using System;
using System.Collections.Generic;
using System.Text;
using ExcepcionesPropias;
using LogicaNegocio.Enums;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Montura : Equipo
    {
        public TipoMontura Tipo { get; set; }
        public decimal CargaUtilKg { get; set; }
        public bool EsComputarizada { get; set; }

        public override void Validar()
        {
            base.Validar();

            if (!Enum.IsDefined(typeof(TipoMontura), Tipo))
                throw new DatosInvalidosException("Tipo de montura inválido");

            if (CargaUtilKg <= 0)
                throw new DatosInvalidosException("La carga útil debe ser mayor a 0");
        }
    }
}
