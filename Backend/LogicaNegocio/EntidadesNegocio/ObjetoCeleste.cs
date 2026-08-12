using ExcepcionesPropias;
using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesDominio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class ObjetoCeleste:IValidable
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public TipoCuerpoCeleste Tipo { get; set; }
        public decimal MagnitudAparente { get; set; }
        public List<Observacion> Observaciones { get; set; }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Nombre))
                throw new DatosInvalidosException("Debe ingresar nombre del objeto celeste");

            if (!Enum.IsDefined(typeof(TipoCuerpoCeleste), Tipo))
                throw new DatosInvalidosException("Tipo de objeto celeste inválido");
        }
    }
}