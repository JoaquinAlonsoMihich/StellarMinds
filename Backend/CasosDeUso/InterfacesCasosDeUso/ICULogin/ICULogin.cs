
using CasosDeUso.DTOs.DTOsLogin;

namespace CasosDeUso.InterfacesCasosDeUso.ICULogin
{
    public interface ICULogin
    {
        LoginRespuestaDTO Ejecutar(LoginDTO datos);
    }
}
