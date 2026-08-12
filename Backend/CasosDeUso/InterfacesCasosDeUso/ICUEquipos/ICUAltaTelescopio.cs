using CasosDeUso.DTOs.DTOsEquipo;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.InterfacesCasosDeUso.ICUEquipos
{
   public interface ICUAltaTelescopio
    {
        int Ejecutar(DTOAltaTelescopio dto);
    }
}
