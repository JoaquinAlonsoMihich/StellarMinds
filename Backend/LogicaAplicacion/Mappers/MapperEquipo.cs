using CasosDeUso.DTOs.DTOsEquipo;
using ExcepcionesPropias;
using LogicaNegocio.EntidadesNegocio;
using System;

namespace LogicaAplicacion.Mappers
{
    public class MapperEquipo
    {
        public static Telescopio DTOAltaTelescopioToTelescopio(DTOAltaTelescopio dto)
        {
            if (dto == null)
                throw new DatosInvalidosException("Datos incorrectos");

            Telescopio telescopio = new Telescopio
            {
                Marca = dto.Marca,
                Modelo = dto.Modelo,
                CantidadDisponible = dto.CantidadDisponible,
                AperturaMm = dto.AperturaMm,
                RelacionFocal = dto.RelacionFocal,
                DistanciaFocalMm = dto.DistanciaFocalMm,
                PesoKg = dto.PesoKg
            };

            telescopio.Validar();
            return telescopio;
        }

        public static Montura DTOAltaMonturaToMontura(DTOAltaMontura dto)
        {
            if (dto == null)
                throw new DatosInvalidosException("Datos incorrectos");

            Montura montura = new Montura
            {
                Marca = dto.Marca,
                Modelo = dto.Modelo,
                CantidadDisponible = dto.CantidadDisponible,
                Tipo = dto.TipoMontura,
                CargaUtilKg = dto.CargaUtilKg,
                EsComputarizada = dto.EsComputarizada
            };

            montura.Validar();
            return montura;
        }

        public static Camara DTOAltaCamaraToCamara(DTOAltaCamara dto)
        {
            if (dto == null)
                throw new DatosInvalidosException("Datos incorrectos");

            Camara camara = new Camara
            {
                Marca = dto.Marca,
                Modelo = dto.Modelo,
                CantidadDisponible = dto.CantidadDisponible,
                TipoSensor = dto.TipoSensor,
                Resolucion = dto.Resolucion,
                TamanoPixelMicras = dto.TamanoPixelMicras
            };

            camara.Validar();
            return camara;
        }

        public static Ocular DTOAltaOcularToOcular(DTOAltaOcular dto)
        {
            if (dto == null)
                throw new DatosInvalidosException("Datos incorrectos");

            Ocular ocular = new Ocular
            {
                Marca = dto.Marca,
                Modelo = dto.Modelo,
                CantidadDisponible = dto.CantidadDisponible,
                DiametroMm = dto.DiametroMm,
                CampoVisionGrados = dto.CampoVisionGrados
            };

            ocular.Validar();
            return ocular;
        }

        public static DTOEditarTelescopio TelescopioToDTOEditarTelescopio(Telescopio telescopio)
        {
            if (telescopio == null)
                throw new DatosInvalidosException("Telescopio inválido");

            return new DTOEditarTelescopio
            {
                Id = telescopio.Id,
                Marca = telescopio.Marca,
                Modelo = telescopio.Modelo,
                CantidadDisponible = telescopio.CantidadDisponible,
                AperturaMm = telescopio.AperturaMm,
                RelacionFocal = telescopio.RelacionFocal,
                DistanciaFocalMm = telescopio.DistanciaFocalMm,
                PesoKg = telescopio.PesoKg
            };
        }

        public static Telescopio DTOEditarTelescopioToTelescopio(DTOEditarTelescopio dto)
        {
            if (dto == null)
                throw new DatosInvalidosException("Datos incorrectos");

            Telescopio telescopio = new Telescopio
            {
                Id = dto.Id,
                Marca = dto.Marca,
                Modelo = dto.Modelo,
                CantidadDisponible = dto.CantidadDisponible,
                AperturaMm = dto.AperturaMm,
                RelacionFocal = dto.RelacionFocal,
                DistanciaFocalMm = dto.DistanciaFocalMm,
                PesoKg = dto.PesoKg
            };

            telescopio.Validar();
            return telescopio;
        }

        public static DTOEditarMontura MonturaToDTOEditarMontura(Montura montura)
        {
            if (montura == null)
                throw new DatosInvalidosException("Montura inválida");

            return new DTOEditarMontura
            {
                Id = montura.Id,
                Marca = montura.Marca,
                Modelo = montura.Modelo,
                CantidadDisponible = montura.CantidadDisponible,
                TipoMontura = montura.Tipo,
                CargaUtilKg = montura.CargaUtilKg,
                EsComputarizada = montura.EsComputarizada
            };
        }

        public static Montura DTOEditarMonturaToMontura(DTOEditarMontura dto)
        {
            if (dto == null)
                throw new DatosInvalidosException("Datos incorrectos");

            Montura montura = new Montura
            {
                Id = dto.Id,
                Marca = dto.Marca,
                Modelo = dto.Modelo,
                CantidadDisponible = dto.CantidadDisponible,
                Tipo = dto.TipoMontura,
                CargaUtilKg = dto.CargaUtilKg,
                EsComputarizada = dto.EsComputarizada
            };

            montura.Validar();
            return montura;
        }

        public static DTOEditarCamara CamaraToDTOEditarCamara(Camara camara)
        {
            if (camara == null)
                throw new DatosInvalidosException("Camara inválida");

            return new DTOEditarCamara
            {
                Id = camara.Id,
                Marca = camara.Marca,
                Modelo = camara.Modelo,
                CantidadDisponible = camara.CantidadDisponible,
                TipoSensor = camara.TipoSensor,
                Resolucion = camara.Resolucion,
                TamanoPixelMicras = camara.TamanoPixelMicras
            };
        }

        public static Camara DTOEditarCamaraToCamara(DTOEditarCamara dto)
        {
            if (dto == null)
                throw new DatosInvalidosException("Datos incorrectos");

            Camara camara = new Camara
            {
                Id = dto.Id,
                Marca = dto.Marca,
                Modelo = dto.Modelo,
                CantidadDisponible = dto.CantidadDisponible,
                TipoSensor = dto.TipoSensor,
                Resolucion = dto.Resolucion,
                TamanoPixelMicras = dto.TamanoPixelMicras
            };

            camara.Validar();
            return camara;
        }

        public static DTOEditarOcular OcularToDTOEditarOcular(Ocular ocular)
        {
            if (ocular == null)
                throw new DatosInvalidosException("Ocular inválido");

            return new DTOEditarOcular
            {
                Id = ocular.Id,
                Marca = ocular.Marca,
                Modelo = ocular.Modelo,
                CantidadDisponible = ocular.CantidadDisponible,
                DiametroMm = ocular.DiametroMm,
                CampoVisionGrados = ocular.CampoVisionGrados
            };
        }

        public static Ocular DTOEditarOcularToOcular(DTOEditarOcular dto)
        {
            if (dto == null)
                throw new DatosInvalidosException("Datos incorrectos");

            Ocular ocular = new Ocular
            {
                Id = dto.Id,
                Marca = dto.Marca,
                Modelo = dto.Modelo,
                CantidadDisponible = dto.CantidadDisponible,
                DiametroMm = dto.DiametroMm,
                CampoVisionGrados = dto.CampoVisionGrados
            };

            ocular.Validar();
            return ocular;
        }

        public static IEnumerable<DTOListadoEquipo> ListEquiposToListDTOListadoEquipo(List<Equipo> equipos)
        {
            List<DTOListadoEquipo> dtosEquipos = new List<DTOListadoEquipo>();

            dtosEquipos = equipos.Select(e => EquipoToDTOListadoEquipo(e)).ToList();

            return dtosEquipos;
        }

        public static DTOListadoEquipo EquipoToDTOListadoEquipo(Equipo equipo)
        {
            if (equipo == null)
                throw new DatosInvalidosException("Equipo invalido");

            DTOListadoEquipo dto = new DTOListadoEquipo()
            {
                Id = equipo.Id,
                Marca = equipo.Marca,
                Modelo = equipo.Modelo,
                CantidadDisponible = equipo.CantidadDisponible
            };

            if (equipo is Telescopio)
            {
                dto.TipoEquipo = "Telescopio";
            }
            else if (equipo is Montura)
            {
                dto.TipoEquipo = "Montura";
            }
            else if (equipo is Camara)
            {
                dto.TipoEquipo = "Camara";
            }
            else if (equipo is Ocular)
            {
                dto.TipoEquipo = "Ocular";
            }

            return dto;
        }
    }
}