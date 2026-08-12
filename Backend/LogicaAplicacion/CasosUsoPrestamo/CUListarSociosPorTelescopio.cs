using CasosDeUso.DTOs.DTOsUsuario;
using CasosDeUso.InterfacesCasosDeUso.ICUPrestamos;
using ExcepcionesPropias;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUsoPrestamo
{
    public class CUListarSociosPorTelescopio : ICUListarSociosPorTelescopio
    {
        private IRepositorioPrestamo _repoPrestamo;
        public CUListarSociosPorTelescopio(IRepositorioPrestamo repoPrestamo)
        {
            _repoPrestamo = repoPrestamo;
        }

        public IEnumerable<DTOListadoSocioTelescopio> Ejecutar(int telescopioId)
        {
            if (telescopioId <= 0)
                throw new DatosInvalidosException("Telescopio invalido");

            List<Usuario> socios = _repoPrestamo.FindSociosPorTelescopio(telescopioId);
            return MapperUsuario.ListUsuariosToDTOListadoSocioTelescopio(socios);
        }
    }
}
