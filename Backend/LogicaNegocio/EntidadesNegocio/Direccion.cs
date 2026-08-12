using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    [Owned]
    public class Direccion
    {
        public string Calle {  get; set; }
        public string NumeroPuerta { get; set; }
    }
}
