using CasosDeUso.DTOs.DTOsEquipo;

namespace CasosDeUso.InterfacesCasosDeUso.ICUEquipos
{
    public interface ICUObtenerCamara
    {
        DTOEditarCamara Ejecutar(int id);
    }
}