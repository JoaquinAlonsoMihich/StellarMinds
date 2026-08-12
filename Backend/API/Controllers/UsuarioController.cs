using CasosDeUso.DTOs.DTOsUsuario;
using CasosDeUso.InterfacesCasosDeUso.ICUUsuarios;
using ExcepcionesPropias;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private ICUAltaUsuario _cuAltaUsuario;
        private ICUListarSocios _cuListarSocios;
        private ICUListarCoordinadores _cuListarCoordinadores;

        public UsuarioController(ICUAltaUsuario cuAltaUsuario, ICUListarSocios cuListarSocios, ICUListarCoordinadores cuListarCoordinadores)
        {
            _cuAltaUsuario = cuAltaUsuario;
            _cuListarSocios = cuListarSocios;
            _cuListarCoordinadores = cuListarCoordinadores;
        }

        // POST api/Usuario
        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpPost]
        public IActionResult Post([FromBody] DTOAltaUsuario dtoUsuario)
        {
            try
            {
                if (dtoUsuario == null)
                {
                    return BadRequest("Debe enviar los datos del usuario.");
                }

                int id = _cuAltaUsuario.Ejecutar(dtoUsuario);

                return Created($"/api/Usuario/{id}", id);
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
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET api/Usuario/socios
        [Authorize(Roles = "COORDINADOR")]
        [HttpGet("socios")]
        public IActionResult GetSocios()
        {
            try
            {
                return Ok(_cuListarSocios.Ejecutar());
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

        // GET api/Usuario/coordinadores
        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpGet("coordinadores")]
        public IActionResult GetCoordinadores()
        {
            try
            {
                return Ok(_cuListarCoordinadores.Ejecutar());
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