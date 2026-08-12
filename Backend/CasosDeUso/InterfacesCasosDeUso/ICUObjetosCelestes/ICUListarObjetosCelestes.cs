using CasosDeUso.DTOs.DTOsObjetoCeleste;
using System.Collections.Generic;

namespace CasosDeUso.InterfacesCasosDeUso.ICUObjetosCelestes
{
    public interface ICUListarObjetosCelestes
    {
        IEnumerable<DTOListadoObjetoCeleste> Ejecutar();
    }
}