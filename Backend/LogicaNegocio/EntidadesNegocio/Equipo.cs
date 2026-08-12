using ExcepcionesPropias;
using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesDominio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Equipo : IValidable
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int CantidadDisponible { get; set; }
        public List<Prestamo> Prestamos { get; set; } = new List<Prestamo>();

        public virtual void Validar()
        {
            if (string.IsNullOrWhiteSpace(Marca))
            {
                throw new DatosInvalidosException("Debe ingresar la marca");
            }

            if (string.IsNullOrWhiteSpace(Modelo))
            {
                throw new DatosInvalidosException("Debe ingresar el modelo");
            }

            if (CantidadDisponible < 0)
            {
                throw new DatosInvalidosException("La cantidad disponible no puede ser negativa");
            }
        }
    }
}