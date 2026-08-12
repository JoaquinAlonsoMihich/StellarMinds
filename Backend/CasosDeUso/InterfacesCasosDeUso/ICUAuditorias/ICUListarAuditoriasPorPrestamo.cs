using CasosDeUso.DTOs.DTOsAuditoria;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.InterfacesCasosDeUso.ICUAuditorias
{
    public interface ICUListarAuditoriasPorPrestamo
    {
        IEnumerable<DTODetalleAuditoria> Ejecutar(int prestamoId);
    }
}
