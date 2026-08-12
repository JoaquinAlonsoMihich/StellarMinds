using ExcepcionesPropias;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.ValueObjects
{
    [Owned]
    public class ContraseniaVO
    {
        public string Valor { get; set; }
        public ContraseniaVO() { }
        public ContraseniaVO(string valor)
        {
            Valor = valor;
            Validar();
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Valor))
                throw new DatosInvalidosException("Debe ingresar una contraseña");

            if (Valor.Length < 8)
                throw new DatosInvalidosException("La contraseña debe tener al menos 8 caracteres");

            if (!Valor.Any(char.IsUpper))
                throw new DatosInvalidosException("La contraseña debe tener al menos una mayúscula");

            if (!Valor.Any(char.IsLower))
                throw new DatosInvalidosException("La contraseña debe tener al menos una minúscula");

            if (!Valor.Any(char.IsDigit))
                throw new DatosInvalidosException("La contraseña debe tener al menos un número");

            if (!Valor.Any(c => !char.IsLetterOrDigit(c)))
                throw new DatosInvalidosException("La contraseña debe tener al menos un carácter especial");
        }
    }
}
