using ExcepcionesPropias;
using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesDominio;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Prestamo: IValidable
    {
        public int Id { get; set; }

        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
        public EstadoPrestamo Estado { get; set; }
        public List<Equipo> Equipos { get; set; } = new List<Equipo>();

        public void Validar()
        {
            // Validaciones de prestamo
            ValidarUsuario();
            ValidarFechas();
            ValidarEquipos();
            ValidarDisponibilidad();
            ValidarCompatibilidad();
        }

        private void ValidarUsuario() // Valido el socio
        {
            if (UsuarioId <= 0)
                throw new DatosInvalidosException("Debe seleccionar un socio");
        }

        private void ValidarFechas() // Valido las fechas
        {
            if (FechaInicio == DateTime.MinValue)
                throw new DatosInvalidosException("Debe ingresar una fecha de inicio");

            if (FechaFin == DateTime.MinValue)
                throw new DatosInvalidosException("Debe ingresar una fecha de fin");

            if (FechaFin < FechaInicio)
                throw new DatosInvalidosException("La fecha de fin no puede ser anterior a la fecha de inicio");
        }
        private void ValidarEquipos()
        {
            if (Equipos == null || Equipos.Count == 0)
                throw new DatosInvalidosException("Debe seleccionar equipos para el prestamo");

            //Obtengo los tipos de equipos
            Telescopio telescopio = Equipos.OfType<Telescopio>().FirstOrDefault();
            Montura montura = Equipos.OfType<Montura>().FirstOrDefault();
            Camara camara = Equipos.OfType<Camara>().FirstOrDefault();
            Ocular ocular = Equipos.OfType<Ocular>().FirstOrDefault();

            // 1. Siempre hay telescopio
            if (telescopio == null)
                throw new DatosInvalidosException("Debe seleccionar un telescopio");

            // 2. Siempre hay montura
            if (montura == null)
                throw new DatosInvalidosException("Debe seleccionar una montura");

            // 3. Tiene q haber camara u ocular
            if (camara == null && ocular == null)
                throw new DatosInvalidosException("Debe seleccionar una camara o un ocular");

            // 4. No mas de un telescopio
            if (Equipos.OfType<Telescopio>().Count() > 1)
                throw new DatosInvalidosException("Solo se puede seleccionar un telescopio");

            // 5. No mas de una montura
            if (Equipos.OfType<Montura>().Count() > 1)
                throw new DatosInvalidosException("Solo se puede seleccionar una montura");

            // 6. No mas de una camara
            if (Equipos.OfType<Camara>().Count() > 1)
                throw new DatosInvalidosException("Solo se puede seleccionar una camara");

            // 7. No mas de un ocular
            if (Equipos.OfType<Ocular>().Count() > 1)
                throw new DatosInvalidosException("Solo se puede seleccionar un ocular");

            //8. Valido que no haya camara y ocular a la misma vez

            if (camara != null && ocular != null)
                throw new DatosInvalidosException("No se puede seleccionar una camara y un ocular a la misma vez");
        }

        private void ValidarDisponibilidad() // Valido que haya stock
        {
            foreach (Equipo equipo in Equipos) 
            {
                if (equipo.CantidadDisponible <= 0)
                {
                    throw new ConflictException("El equipo " + equipo.Marca + " " + equipo.Modelo + " no tiene disponibilidad");
                }
            }
        }

        private void ValidarCompatibilidad() // Valido que sea compatible
        {
            // 1. Obtengo peso del telescopio
            Telescopio telescopio = Equipos.OfType<Telescopio>().FirstOrDefault();

            // 2. Busco si la montura aguanta el peso del telescopio
            Montura montura = Equipos.OfType<Montura>().FirstOrDefault();

            // 3. Si es camara es astrofotografia
            Camara camara = Equipos.OfType<Camara>().FirstOrDefault();

            // 4. Sin camara o montura no se hace el prestamo
            if (telescopio == null || montura == null)
                return;

            // 5. Veo si aguanta peso
            if (montura.CargaUtilKg < telescopio.PesoKg)
                throw new DatosInvalidosException("La montura no soporta el peso del telescopio seleccionado");

            // 6. Si es camara veo el tipo de montura
            if (camara != null &&
                montura.Tipo != TipoMontura.ECUATORIAL &&
                montura.Tipo != TipoMontura.HIBRIDA)
            {
                throw new DatosInvalidosException("Para astrofotografía con cámara, la montura debe ser ecuatorial o híbrida");
            }
        }

        public void DescontarDisponibilidadEquipos() // Descuento cantidad prestada
        {
            foreach (Equipo equipo in Equipos)
            {
                equipo.CantidadDisponible--;
            }
        }

        // Baja prestamo
        public void Devolver()
        {
            // Verifico EN PRESTAMO
            if (Estado != EstadoPrestamo.EN_PRESTAMO)
                throw new ConflictException("Solo se pueden devolver préstamos que estén en préstamo");

            // Valido que tenga equipos
            if (Equipos == null || Equipos.Count == 0)
                throw new DatosInvalidosException("El préstamo no tiene equipos asociados");

            // Devuelvo cantidades
            foreach (Equipo equipo in Equipos)
            {
                equipo.CantidadDisponible++;
            }

            // CAmbio estado
            Estado = EstadoPrestamo.DEVUELTO;
        }
    }
}