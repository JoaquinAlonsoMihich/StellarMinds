using CasosDeUso.DTOs.DTOsAuditoria;
using CasosDeUso.InterfacesCasosDeUso.ICUAuditorias;
using ExcepcionesPropias;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAplicacion.CasosUsoAuditoria
{
    public class CUListarPrestamosAuditables : ICUListarPrestamosAuditables
    {
        private IRepositorioAuditoria _repoAuditoria;
        private IRepositorioUsuario _repoUsuario;

        public CUListarPrestamosAuditables(IRepositorioAuditoria repoAuditoria, IRepositorioUsuario repoUsuario)
        {
            _repoAuditoria = repoAuditoria;
            _repoUsuario = repoUsuario;
        }

        public IEnumerable<DTOListadoPrestamoAuditoria> Ejecutar(int coordinadorId)
        {
            if (coordinadorId < 0)
                throw new DatosInvalidosException("El coordinador no es valido");

            List<Auditoria> auditorias;

            if (coordinadorId > 0)
            {
                auditorias = _repoAuditoria.FindByCoordinador(coordinadorId);
            }
            else
            {
                auditorias = _repoAuditoria.FindAll();
            }

            List<DTOListadoPrestamoAuditoria> dtos = new List<DTOListadoPrestamoAuditoria>();

            var grupos = auditorias.GroupBy(a => a.PrestamoId);

            foreach (var grupo in grupos)
            {
                Auditoria ultimaAuditoria = grupo.OrderByDescending(a => a.Fecha)
                    .First();

                int cantidadAcciones = grupo.Count();

                Usuario usuario = _repoUsuario.FindById(ultimaAuditoria.UsuarioId);

                DTOListadoPrestamoAuditoria dto = MapperAuditoria.AuditoriaToDTOListadoPrestamoAuditoria(
                        ultimaAuditoria,
                        usuario,
                        cantidadAcciones
                    );

                dtos.Add(dto);
            }

            dtos = dtos
                .OrderByDescending(d => d.FechaUltimaAccion)
                .ToList();

            return dtos;
        }
    }
}