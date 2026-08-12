using CasosDeUso.DTOs.DTOsEquipo;
using LogicaNegocio.EntidadesNegocio;

namespace CasosDeUso.InterfacesCasosDeUso.ICUEquipos
{
    public interface ICUObtenerEquipo
    {
        DTOListadoEquipo Ejecutar(int id);
    }
}