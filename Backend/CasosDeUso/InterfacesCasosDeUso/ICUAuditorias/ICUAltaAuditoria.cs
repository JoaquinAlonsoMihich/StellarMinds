using CasosDeUso.DTOs.DTOsAuditoria;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.InterfacesCasosDeUso.ICUAuditorias
{
    public interface ICUAltaAuditoria
    {
        void Ejecutar(DTOAltaAuditoria dto);
    }
}
