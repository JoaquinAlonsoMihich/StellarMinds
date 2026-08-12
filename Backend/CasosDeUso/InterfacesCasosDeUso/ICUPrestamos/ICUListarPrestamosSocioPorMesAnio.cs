using System;
using System.Collections.Generic;
using System.Text;
using CasosDeUso.DTOs.DTOsPrestamo;

namespace CasosDeUso.InterfacesCasosDeUso.ICUPrestamos
{
    public interface ICUListarPrestamosSocioPorMesAnio
    {
        IEnumerable<DTOListadoPrestamoSocio> Ejecutar(int usuarioId, int mes, int anio);
    }
}
