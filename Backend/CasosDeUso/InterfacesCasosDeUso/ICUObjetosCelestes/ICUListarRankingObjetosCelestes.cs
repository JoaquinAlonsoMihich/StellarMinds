using CasosDeUso.DTOs.DTOsObjetoCeleste;
using System.Collections.Generic;

namespace CasosDeUso.InterfacesCasosDeUso.ICUObjetosCelestes
{
    public interface ICUListarRankingObjetosCelestes
    {
        IEnumerable<DTORankingObjetoCeleste> Ejecutar();
    }
}
