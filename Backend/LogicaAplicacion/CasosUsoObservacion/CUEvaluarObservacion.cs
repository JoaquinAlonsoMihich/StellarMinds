using CasosDeUso.DTOs.DTOsObservacion;
using CasosDeUso.InterfacesCasosDeUso.ICUObservaciones;
using CasosDeUso.InterfacesServicios;
using ExcepcionesPropias;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Linq;

namespace LogicaAplicacion.CasosUsoObservacion
{
    public class CUEvaluarObservacion : ICUEvaluarObservacion
    {
        private IRepositorioPrestamo _repoPrestamo;
        private IRepositorioObjetoCeleste _repoObjetoCeleste;
        private IServicioGeminiObservacion _servicioGemini;

        public CUEvaluarObservacion(
            IRepositorioPrestamo repoPrestamo,
            IRepositorioObjetoCeleste repoObjetoCeleste,
            IServicioGeminiObservacion servicioGemini)
        {
            _repoPrestamo = repoPrestamo;
            _repoObjetoCeleste = repoObjetoCeleste;
            _servicioGemini = servicioGemini;
        }

        public DTOResultadoEvaluacionObservacion Ejecutar(DTOAltaObservacion dto)
        {
            ValidarDatosBase(dto);

            Prestamo prestamo = _repoPrestamo.FindById(dto.PrestamoId);

            ValidarPrestamo(dto, prestamo);

            ObjetoCeleste objetoCeleste = _repoObjetoCeleste.FindById(dto.ObjetoCelesteId);

            Telescopio telescopio = prestamo.Equipos.OfType<Telescopio>().FirstOrDefault();

            if (telescopio == null)
            {
                throw new ConflictException("El préstamo no tiene telescopio asociado");
            }

            Camara camara = prestamo.Equipos.OfType<Camara>().FirstOrDefault();
            Ocular ocular = prestamo.Equipos.OfType<Ocular>().FirstOrDefault();

            DTOResultadoGeminiObservacion resultadoGemini;

            if (camara != null)
            {
                DTOConsultaGeminiAstrofotografia consulta = CrearConsultaAstrofotografia(telescopio, camara, objetoCeleste);
                resultadoGemini = _servicioGemini.EvaluarAstrofotografia(consulta);
            }
            else
            {
                if (ocular == null)
                {
                    throw new DatosInvalidosException("El préstamo debe tener cámara u ocular asociado");
                }

                DTOConsultaGeminiVisual consulta = CrearConsultaVisual(telescopio, ocular, objetoCeleste);
                resultadoGemini = _servicioGemini.EvaluarVisual(consulta);
            }

            DTOResultadoEvaluacionObservacion resultado = new DTOResultadoEvaluacionObservacion()
            {
                UsuarioId = dto.UsuarioId,
                PrestamoId = dto.PrestamoId,
                ObjetoCelesteId = dto.ObjetoCelesteId,
                FechaObservacion = dto.FechaObservacion,
                Indicador = resultadoGemini.Indicador,
                Detalle = resultadoGemini.Detalle
            };

            return resultado;
        }

        private void ValidarDatosBase(DTOAltaObservacion dto)
        {
            if (dto == null)
            {
                throw new DatosInvalidosException("Debe ingresar los datos de la observación");
            }

            if (dto.UsuarioId <= 0)
            {
                throw new NotFoundException("No se pudo identificar el socio que registra la observación");
            }

            if (dto.PrestamoId <= 0)
            {
                throw new DatosInvalidosException("Debe seleccionar un préstamo");
            }

            if (dto.ObjetoCelesteId <= 0)
            {
                throw new DatosInvalidosException("Debe seleccionar un objeto celeste");
            }
        }

        private void ValidarPrestamo(DTOAltaObservacion dto, Prestamo prestamo)
        {
            if (prestamo == null)
            {
                throw new NotFoundException("No se encontró el prestamo");
            }

            if (prestamo.UsuarioId != dto.UsuarioId)
            {
                throw new ConflictException("El prestamo seleccionado no pertenece al socio logueado");
            }

            if (prestamo.Estado != EstadoPrestamo.EN_PRESTAMO)
            {
                throw new ConflictException("El prestamo debe estar en estado EN_PRESTAMO");
            }

            if (dto.FechaObservacion.Date < prestamo.FechaInicio.Date ||
                dto.FechaObservacion.Date > prestamo.FechaFin.Date)
            {
                throw new DatosInvalidosException("La fecha de observación debe estar dentro del período de vigencia del préstamo");
            }
        }

        private DTOConsultaGeminiAstrofotografia CrearConsultaAstrofotografia(
            Telescopio telescopio,
            Camara camara,
            ObjetoCeleste objetoCeleste)
        {
            DTOConsultaGeminiAstrofotografia consulta = new DTOConsultaGeminiAstrofotografia()
            {
                telescopio = new DTOGeminiTelescopio()
                {
                    apertura_mm = telescopio.AperturaMm,
                    focal_mm = telescopio.DistanciaFocalMm,
                    relacion_focal = telescopio.RelacionFocal
                },

                camara = new DTOGeminiCamara()
                {
                    sensor = camara.TipoSensor.ToString(),
                    resolucion_px = camara.Resolucion,
                    pixel_size_um = camara.TamanoPixelMicras
                },

                objeto_celeste = new DTOGeminiObjetoCeleste()
                {
                    nombre = objetoCeleste.Nombre,
                    tipo = objetoCeleste.Tipo.ToString()
                }
            };

            return consulta;
        }

        private DTOConsultaGeminiVisual CrearConsultaVisual(
            Telescopio telescopio,
            Ocular ocular,
            ObjetoCeleste objetoCeleste)
        {
            DTOConsultaGeminiVisual consulta = new DTOConsultaGeminiVisual()
            {
                telescopio = new DTOGeminiTelescopio()
                {
                    apertura_mm = telescopio.AperturaMm,
                    focal_mm = telescopio.DistanciaFocalMm,
                    relacion_focal = telescopio.RelacionFocal
                },

                ocular = new DTOGeminiOcular()
                {
                    ocular_focal_mm = ocular.DiametroMm,
                    campo_aparente_grados = ocular.CampoVisionGrados
                },

                objeto_celeste = new DTOGeminiObjetoCeleste()
                {
                    nombre = objetoCeleste.Nombre,
                    tipo = objetoCeleste.Tipo.ToString()
                }
            };

            return consulta;
        }
    }
}