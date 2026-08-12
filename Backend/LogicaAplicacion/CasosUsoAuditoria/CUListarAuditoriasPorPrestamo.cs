using CasosDeUso.DTOs.DTOsAuditoria;
using CasosDeUso.InterfacesCasosDeUso.ICUAuditorias;
using ExcepcionesPropias;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUsoAuditoria
{
    public class CUListarAuditoriasPorPrestamo : ICUListarAuditoriasPorPrestamo
    {
        private IRepositorioAuditoria _repoAuditoria; 
        private IRepositorioUsuario _repoUsuario;

        public CUListarAuditoriasPorPrestamo(IRepositorioAuditoria repoAuditoria, IRepositorioUsuario repoUsuario)
        {
            _repoAuditoria = repoAuditoria;
            _repoUsuario = repoUsuario;
        }

        public IEnumerable<DTODetalleAuditoria> Ejecutar(int prestamoId)
        {
            if (prestamoId <= 0)
                throw new DatosInvalidosException("El préstamo no es valido");

            List<Auditoria> auditorias = _repoAuditoria.FindByPrestamo(prestamoId);

            List<DTODetalleAuditoria> dtos = new List<DTODetalleAuditoria>();

            foreach (Auditoria auditoria in auditorias)
            {
                Usuario usuario = _repoUsuario.FindById(auditoria.UsuarioId);

                DTODetalleAuditoria dto = MapperAuditoria.AuditoriaToDTODetalleAuditoria(auditoria, usuario);
                dtos.Add(dto);
            }

            return dtos;
        }
    }
}