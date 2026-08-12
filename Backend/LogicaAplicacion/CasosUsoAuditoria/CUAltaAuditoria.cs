using CasosDeUso.DTOs.DTOsAuditoria;
using CasosDeUso.InterfacesCasosDeUso.ICUAuditorias;
using ExcepcionesPropias;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;

namespace LogicaAplicacion.CasosUsoAuditoria
{
    public class CUAltaAuditoria : ICUAltaAuditoria
    {
        private IRepositorioAuditoria _repoAuditoria;

        public CUAltaAuditoria(IRepositorioAuditoria repoAuditoria)
        {
            _repoAuditoria = repoAuditoria;
        }

        public void Ejecutar(DTOAltaAuditoria dto)
        {
            if (dto == null)
                throw new DatosInvalidosException("Ingrese los datos");

            if (dto.PrestamoId <= 0)
                throw new DatosInvalidosException("Id de prestamo incorrecto");

            if (dto.UsuarioId <= 0)
                throw new DatosInvalidosException("Id de usuario incorrecto");

            Auditoria auditoria = MapperAuditoria.DTOAltaAuditoriaToAuditoria(dto);
            _repoAuditoria.Add(auditoria);
        }
    }
}