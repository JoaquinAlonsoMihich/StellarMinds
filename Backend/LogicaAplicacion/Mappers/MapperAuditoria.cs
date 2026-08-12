using CasosDeUso.DTOs.DTOsAuditoria;
using ExcepcionesPropias;
using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.Mappers
{
    public class MapperAuditoria
    {
        public static Auditoria DTOAltaAuditoriaToAuditoria(DTOAltaAuditoria dto)
        {
            Auditoria auditoria = new Auditoria()
            {
                Fecha = DateTime.Now,
                Accion = dto.Accion,
                PrestamoId = dto.PrestamoId,
                UsuarioId = dto.UsuarioId
            };
            return auditoria;
        }

        public static DTOListadoPrestamoAuditoria AuditoriaToDTOListadoPrestamoAuditoria(Auditoria auditoria, Usuario usuario, int cantidadAcciones)
        {
            if (auditoria == null)
                throw new DatosInvalidosException("La auditoria no puede ser nula");

            if (usuario == null)
                throw new DatosInvalidosException("El usuario no puede ser nulo");

            DTOListadoPrestamoAuditoria dto = new DTOListadoPrestamoAuditoria()
            {
                PrestamoId = auditoria.PrestamoId,
                CoordinadorId = usuario.Id,
                NombreCoordinador = usuario.NombreCompleto,
                CantidadAcciones = cantidadAcciones,
                UltimaAccion = auditoria.Accion.ToString(),
                FechaUltimaAccion = auditoria.Fecha
            };

            return dto;
        }

        public static DTODetalleAuditoria AuditoriaToDTODetalleAuditoria(Auditoria auditoria, Usuario usuario)
        {
            if (auditoria == null)
                throw new DatosInvalidosException("La auditoría no puede ser nula");

            if (usuario == null)
                throw new DatosInvalidosException("El usuario no puede ser nulo");

            DTODetalleAuditoria dto = new DTODetalleAuditoria()
            {
                Id = auditoria.Id,
                PrestamoId = auditoria.PrestamoId,
                Fecha = auditoria.Fecha,
                UsuarioId = usuario.Id,
                NombreUsuario = usuario.NombreCompleto,
                Accion = auditoria.Accion.ToString()
            };

            return dto;
        }
    }
}
