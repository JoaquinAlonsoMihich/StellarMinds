using CasosDeUso.DTOs.DTOsEquipo;

namespace CasosDeUso.InterfacesCasosDeUso.ICUEquipos
{
    public interface ICUObtenerTelescopio
    {
        DTOEditarTelescopio Ejecutar(int id);
    }
}