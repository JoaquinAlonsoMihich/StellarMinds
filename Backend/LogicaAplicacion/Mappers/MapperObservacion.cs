using CasosDeUso.DTOs.DTOsObservacion;
using ExcepcionesPropias;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.Enums;
using System;

namespace LogicaAplicacion.Mappers
{
    public class MapperObservacion
    {
        public static Observacion DTOAltaObservacionToObservacion(
            DTOAltaObservacion dto,
            Prestamo prestamo,
            ObjetoCeleste objetoCeleste,
            DTOResultadoGeminiObservacion resultadoGemini)
        {
            if (dto == null)
            {
                throw new DatosInvalidosException("Debe ingresar los datos de la observación");
            }

            if (prestamo == null)
            {
                throw new DatosInvalidosException("El prestamo no puede ser nulo");
            }

            if (objetoCeleste == null)
            {
                throw new DatosInvalidosException("El objeto celeste no puede ser nulo");
            }

            if (resultadoGemini == null)
            {
                throw new DatosInvalidosException("No se pudo obtener la evaluación del equipo");
            }

            IndicadorAdecuacion indicador = ConvertirIndicador(resultadoGemini.Indicador);

            string detalle = resultadoGemini.Detalle;

            if (detalle == null)
            {
                detalle = "";
            }

            if (detalle.Length > 300)
            {
                detalle = detalle.Substring(0, 300);
            }

            Observacion observacion = new Observacion()
            {
                FechaObservacion = dto.FechaObservacion,
                PrestamoId = prestamo.Id,
                Prestamo = prestamo,
                ObjetoCelesteId = objetoCeleste.Id,
                ObjetoCeleste = objetoCeleste,
                Indicador = indicador,
                Detalle = detalle
            };

            return observacion;
        }

        private static IndicadorAdecuacion ConvertirIndicador(string indicadorGemini)
        {
            if (string.IsNullOrWhiteSpace(indicadorGemini))
            {
                throw new ConflictException("Gemini no devolvió un indicador de adecuación");
            }

            string indicador = indicadorGemini.Trim().ToUpper();

            if (indicador == "IDEAL")
            {
                return IndicadorAdecuacion.IDEAL;
            }

            if (indicador == "ADECUADO")
            {
                return IndicadorAdecuacion.ADECUADO;
            }

            if (indicador == "NO RECOMENDABLE" || indicador == "NO_RECOMENDABLE")
            {
                return IndicadorAdecuacion.NO_RECOMENDABLE;
            }

            throw new ConflictException("Gemini devolvió un indicador no válido");
        }
    }
}