using CasosDeUso.DTOs.DTOsPrestamo;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.Enums;
using System.Collections.Generic;

namespace LogicaAplicacion.Mappers
{
    public class MapperPrestamo
    {
        public static Prestamo DTOAltaPrestamoToPrestamo(DTOAltaPrestamo dto, List<Equipo> equipos)
        {
            Prestamo prestamo = new Prestamo()
            {
                FechaInicio = dto.FechaInicio,
                FechaFin = dto.FechaFin,
                UsuarioId = dto.UsuarioId,
                Estado = EstadoPrestamo.EN_PRESTAMO,
                Equipos = equipos
            };

            return prestamo;
        }

        public static DTOListadoPrestamo PrestamoToDTOListadoPrestamo(Prestamo prestamo)
        {
            DTOListadoPrestamo dto = new DTOListadoPrestamo()
            {
                Id = prestamo.Id,
                FechaInicio = prestamo.FechaInicio,
                FechaFin = prestamo.FechaFin,
                Estado = prestamo.Estado.ToString(),
                NombreSocio = prestamo.Usuario.NombreCompleto,
                Equipos = string.Join(" - ", prestamo.Equipos.Select(e => e.Marca + " " + e.Modelo))
            };

            return dto;
        }

        public static IEnumerable<DTOListadoPrestamo> ListPrestamosToListDTOListadoPrestamo(List<Prestamo> prestamos)
        {
            List<DTOListadoPrestamo> dtos = prestamos
                .Select(p => PrestamoToDTOListadoPrestamo(p))
                .ToList();

            return dtos;
        }

        public static DTOListadoPrestamoSocio PrestamoToDTOListadoPrestamoSocio(Prestamo prestamo)
        {
            bool estaAtrasado = prestamo.Estado == EstadoPrestamo.EN_PRESTAMO && DateTime.Today > prestamo.FechaFin.Date;

            DTOListadoPrestamoSocio dto = new DTOListadoPrestamoSocio()
            {
                Id = prestamo.Id,
                FechaInicio = prestamo.FechaInicio,
                FechaFin = prestamo.FechaFin,
                Estado = prestamo.Estado.ToString(),
                Equipos = string.Join(" - ", prestamo.Equipos.Select(e => e.Marca + " " + e.Modelo)),
                EstaAtrasado = estaAtrasado
            };

            return dto;
        }

        public static IEnumerable<DTOListadoPrestamoSocio> ListPrestamosToListDTOListadoPrestamoSocio(List<Prestamo> prestamos)
        {
            List<DTOListadoPrestamoSocio> dtos = prestamos.Select(p => PrestamoToDTOListadoPrestamoSocio(p)).ToList();

            return dtos;
        }
    }
}