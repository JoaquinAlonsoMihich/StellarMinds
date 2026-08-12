using CasosDeUso.DTOs.DTOsLogin;
using CasosDeUso.DTOs.DTOsUsuario;
using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.InterfacesCasosDeUso.ICUUsuarios
{
    public interface ICUAltaUsuario
    {
        int Ejecutar(DTOAltaUsuario dtoUsuario);
    }
}
