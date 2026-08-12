using CasosDeUso.DTOs.DTOsObservacion;
using CasosDeUso.InterfacesCasosDeUso.ICUObservaciones;
using ExcepcionesPropias;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesRepositorios;
using System;

namespace LogicaAplicacion.CasosUsoObservacion
{
    public class CUConfirmarObservacion : ICUConfirmarObservacion
    {
        private IRepositorioObservacion _repoObservacion;
        private IRepositorioPrestamo _repoPrestamo;
        private IRepositorioObjetoCeleste _repoObjetoCeleste;

        public CUConfirmarObservacion(
            IRepositorioObservacion repoObservacion,
            IRepositorioPrestamo repoPrestamo,
            IRepositorioObjetoCeleste repoObjetoCeleste)
        {
            _repoObservacion = repoObservacion;
            _repoPrestamo = repoPrestamo;
            _repoObjetoCeleste = repoObjetoCeleste;
        }

        public int Ejecutar(DTOConfirmarObservacion dto)
        {
            ValidarDatosBase(dto);

            Prestamo prestamo = _repoPrestamo.FindById(dto.PrestamoId);

            ValidarPrestamo(dto, prestamo);

            ObjetoCeleste objetoCeleste = _repoObjetoCeleste.FindById(dto.ObjetoCelesteId);

            DTOResultadoGeminiObservacion resultadoGemini = new DTOResultadoGeminiObservacion()
            {
                Indicador = dto.Indicador,
                Detalle = dto.Detalle
            };

            DTOAltaObservacion dtoAlta = new DTOAltaObservacion()
            {
                UsuarioId = dto.UsuarioId,
                PrestamoId = dto.PrestamoId,
                ObjetoCelesteId = dto.ObjetoCelesteId,
                FechaObservacion = dto.FechaObservacion
            };

            Observacion observacion = MapperObservacion.DTOAltaObservacionToObservacion(
                dtoAlta,
                prestamo,
                objetoCeleste,
                resultadoGemini
            );

            _repoObservacion.Add(observacion);

            return observacion.Id;
        }

        private void ValidarDatosBase(DTOConfirmarObservacion dto)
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

            if (string.IsNullOrWhiteSpace(dto.Indicador))
            {
                throw new ConflictException("Debe existir una evaluación previa de Gemini");
            }

            if (dto.Detalle == null)
            {
                dto.Detalle = "";
            }

            if (dto.Detalle.Length > 300)
            {
                dto.Detalle = dto.Detalle.Substring(0, 300);
            }
        }

        private void ValidarPrestamo(DTOConfirmarObservacion dto, Prestamo prestamo)
        {
            if (prestamo == null)
            {
                throw new NotFoundException("No se encontró el préstamo");
            }

            if (prestamo.UsuarioId != dto.UsuarioId)
            {
                throw new ConflictException("El préstamo seleccionado no pertenece al socio logueado");
            }

            if (prestamo.Estado != EstadoPrestamo.EN_PRESTAMO)
            {
                throw new ConflictException("El préstamo debe estar en estado EN_PRESTAMO");
            }

            if (dto.FechaObservacion.Date < prestamo.FechaInicio.Date ||
                dto.FechaObservacion.Date > prestamo.FechaFin.Date)
            {
                throw new DatosInvalidosException("La fecha de observación debe estar dentro del período de vigencia del préstamo");
            }
        }
    }
}