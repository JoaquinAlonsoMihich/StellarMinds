using CasosDeUso.DTOs.DTOsUsuario;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.InterfacesCasosDeUso.ICUPrestamos
{
    public interface ICUListarSociosPorTelescopio
    {
        IEnumerable<DTOListadoSocioTelescopio> Ejecutar(int telescopioId);
    }
}
