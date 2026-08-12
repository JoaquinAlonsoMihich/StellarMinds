using ExcepcionesPropias;
using Microsoft.EntityFrameworkCore;
using System;
using System.Text.RegularExpressions;

namespace LogicaNegocio.ValueObjects
{
    [Owned]
    public class EmailVO
    {
        public string Valor { get; set; }

        public EmailVO() { }
        public EmailVO(string valor)
        {
            Valor = valor;
            Validar();
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Valor))
            {
                throw new DatosInvalidosException("Debe ingresar un email");
            }

            //Validacion con regex.
            string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (!Regex.IsMatch(Valor, patron))
            {
                throw new DatosInvalidosException("El email no tiene un formato valido");
            }
        }
    }
}