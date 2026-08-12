using CasosDeUso.InterfacesCasosDeUso.ICUAuditorias;
using ExcepcionesPropias;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Authorize(Roles = "ADMINISTRADOR")]
    [Route("api/[controller]")]
    [ApiController]
    public class AuditoriaController : ControllerBase
    {
        private ICUListarPrestamosAuditables _cuListarPrestamosAuditables;
        private ICUListarAuditoriasPorPrestamo _cuListarAuditoriasPorPrestamo;

        public AuditoriaController(ICUListarPrestamosAuditables cuListarPrestamosAuditables,ICUListarAuditoriasPorPrestamo cuListarAuditoriasPorPrestamo)
        {
            _cuListarPrestamosAuditables = cuListarPrestamosAuditables;
            _cuListarAuditoriasPorPrestamo = cuListarAuditoriasPorPrestamo;
        }

        // GET api/Auditoria/prestamos
        // GET api/Auditoria/prestamos?coordinadorId=3
        [HttpGet("prestamos")]
        public IActionResult GetPrestamosAuditables([FromQuery] int coordinadorId = 0)
        {
            try
            {
                return Ok(_cuListarPrestamosAuditables.Ejecutar(coordinadorId));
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

        // GET api/Auditoria/prestamo/5
        [HttpGet("prestamo/{prestamoId}")]
        public IActionResult GetAuditoriasPorPrestamo(int prestamoId)
        {
            try
            {
                return Ok(_cuListarAuditoriasPorPrestamo.Ejecutar(prestamoId));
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