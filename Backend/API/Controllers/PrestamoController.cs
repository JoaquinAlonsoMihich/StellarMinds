using CasosDeUso.DTOs.DTOsAuditoria;
using CasosDeUso.DTOs.DTOsPrestamo;
using CasosDeUso.InterfacesCasosDeUso.ICUAuditorias;
using CasosDeUso.InterfacesCasosDeUso.ICUPrestamos;
using ExcepcionesPropias;
using LogicaNegocio.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrestamoController : ControllerBase
    {
        private ICUAltaPrestamo _cuAltaPrestamo;
        private ICUListarPrestamosEnPrestamo _cuListarPrestamosEnPrestamo;
        private ICUDevolverPrestamo _cuDevolverPrestamo;
        private ICUAltaAuditoria _cuAltaAuditoria;
        private ICUListarPrestamosSocioPorMesAnio _cuListarPrestamosSocioPorMesAnio;
        private ICUListarSociosPorTelescopio _cuListarSociosPorTelescopio;
        private ICUObtenerPrestamo _cuObtenerPrestamo;

        public PrestamoController(
            ICUAltaPrestamo cuAltaPrestamo,
            ICUListarPrestamosEnPrestamo cuListarPrestamosEnPrestamo,
            ICUDevolverPrestamo cuDevolverPrestamo,
            ICUAltaAuditoria cuAltaAuditoria,
            ICUListarPrestamosSocioPorMesAnio cuListarPrestamosSocioPorMesAnio,
            ICUListarSociosPorTelescopio cuListarSociosPorTelescopio,
            ICUObtenerPrestamo cuObtenerPrestamo)
        {
            _cuAltaPrestamo = cuAltaPrestamo;
            _cuListarPrestamosEnPrestamo = cuListarPrestamosEnPrestamo;
            _cuDevolverPrestamo = cuDevolverPrestamo;
            _cuAltaAuditoria = cuAltaAuditoria;
            _cuListarPrestamosSocioPorMesAnio = cuListarPrestamosSocioPorMesAnio;
            _cuListarSociosPorTelescopio = cuListarSociosPorTelescopio;
            _cuObtenerPrestamo = cuObtenerPrestamo;
        }

        // POST api/Prestamo
        [Authorize(Roles = "COORDINADOR")]
        [HttpPost]
        public IActionResult Post([FromBody] DTOAltaPrestamo dtoPrestamo)
        {
            try
            {
                if (dtoPrestamo == null)
                {
                    return BadRequest("Debe enviar los datos del préstamo.");
                }

                int id = _cuAltaPrestamo.Ejecutar(dtoPrestamo);

                DTOAltaAuditoria dtoAuditoria = new DTOAltaAuditoria()
                {
                    PrestamoId = id,
                    UsuarioId = dtoPrestamo.CoordinadorId,
                    Accion = AccionAuditoria.ALTA_PRESTAMO
                };

                _cuAltaAuditoria.Ejecutar(dtoAuditoria);

                return Created($"/api/Prestamo/{id}", id);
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

        // GET api/Prestamo/socio/3/en-prestamo
        [Authorize(Roles = "COORDINADOR,SOCIO")]
        [HttpGet("socio/{usuarioId}/en-prestamo")]
        public IActionResult GetPrestamosEnPrestamoPorSocio(int usuarioId)
        {
            try
            {
                return Ok(_cuListarPrestamosEnPrestamo.Ejecutar(usuarioId));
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


        // PUT api/Prestamo/5/devolver
        [Authorize(Roles = "COORDINADOR")]
        [HttpPut("{id}/devolver")]
        public IActionResult Devolver(int id, [FromBody] int coordinadorId)
        {
            try
            {
                if (coordinadorId <= 0)
                {
                    return BadRequest("No se pudo identificar el coordinador que realiza la devolución.");
                }

                _cuDevolverPrestamo.Ejecutar(id);

                DTOAltaAuditoria dtoAuditoria = new DTOAltaAuditoria()
                {
                    PrestamoId = id,
                    UsuarioId = coordinadorId,
                    Accion = AccionAuditoria.DEVOLUCION_PRESTAMO
                };

                _cuAltaAuditoria.Ejecutar(dtoAuditoria);

                return Ok("Préstamo devuelto correctamente");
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

        // GET api/Prestamo/socio/3/mes/5/anio/2026
        [Authorize(Roles = "SOCIO")]
        [HttpGet("socio/{usuarioId}/mes/{mes}/anio/{anio}")]
        public IActionResult GetPrestamosPorSocioMesAnio(int usuarioId, int mes, int anio)
        {
            try
            {
                return Ok(_cuListarPrestamosSocioPorMesAnio.Ejecutar(usuarioId, mes, anio));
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

        //Listar socios x telescopio
        // GET api/Prestamo/telescopio/5/socios
        [Authorize(Roles = "ADMINISTRADOR,COORDINADOR")]
        [HttpGet("telescopio/{telescopioId}/socios")]
        public IActionResult GetSociosPorTelescopio(int telescopioId)
        {
            try
            {
                return Ok(_cuListarSociosPorTelescopio.Ejecutar(telescopioId));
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

        // GET api/Prestamo/5
        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                return Ok(_cuObtenerPrestamo.Ejecutar(id));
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