using CasosDeUso.DTOs.DTOsObservacion;
using CasosDeUso.InterfacesCasosDeUso.ICUObservaciones;
using ExcepcionesPropias;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ObservacionController : ControllerBase
    {
        private ICUEvaluarObservacion _cuEvaluarObservacion;
        private ICUConfirmarObservacion _cuConfirmarObservacion;

        public ObservacionController(
            ICUEvaluarObservacion cuEvaluarObservacion,
            ICUConfirmarObservacion cuConfirmarObservacion)
        {
            _cuEvaluarObservacion = cuEvaluarObservacion;
            _cuConfirmarObservacion = cuConfirmarObservacion;
        }

        // POST api/Observacion/evaluar
        [Authorize(Roles = "SOCIO")]
        [HttpPost("evaluar")]
        public IActionResult Evaluar([FromBody] DTOAltaObservacion dto)
        {
            try
            {
                // Se evalúa la observación consultando Gemini.
                // No se guarda nada en base en este paso.
                DTOResultadoEvaluacionObservacion resultado = _cuEvaluarObservacion.Ejecutar(dto);

                return Ok(resultado);
            }
            catch (DatosInvalidosException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ConflictException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Ocurrió un error inesperado");
            }
        }

        // POST api/Observacion
        [Authorize(Roles = "SOCIO")]
        [HttpPost]
        public IActionResult Post([FromBody] DTOConfirmarObservacion dto)
        {
            try
            {
                // Se confirma y guarda la observación ya evaluada.
                int id = _cuConfirmarObservacion.Ejecutar(dto);

                return Created("/api/Observacion/" + id, id);
            }
            catch (DatosInvalidosException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ConflictException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Ocurrió un error inesperado");
            }
        }
    }
}