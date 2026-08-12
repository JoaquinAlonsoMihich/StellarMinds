using CasosDeUso.DTOs.DTOsUsuario;
using System.Collections.Generic;

namespace CasosDeUso.InterfacesCasosDeUso.ICUUsuarios
{
    public interface ICUListarCoordinadores
    {
        IEnumerable<DTOListadoUsuario> Ejecutar();
    }
}