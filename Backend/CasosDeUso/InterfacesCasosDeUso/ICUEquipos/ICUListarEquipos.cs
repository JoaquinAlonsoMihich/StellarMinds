using CasosDeUso.DTOs.DTOsEquipo;
using System.Collections.Generic;

namespace CasosDeUso.InterfacesCasosDeUso.ICUEquipos
{
    public interface ICUListarEquipos
    {
        IEnumerable<DTOListadoEquipo> Ejecutar();
    }
}