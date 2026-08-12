using CasosDeUso.DTOs.DTOsEquipo;

namespace CasosDeUso.InterfacesCasosDeUso.ICUEquipos
{
    public interface ICUActualizarEquipo
    {
        void Ejecutar(int id, DTOAltaEquipo dto);
    }
}