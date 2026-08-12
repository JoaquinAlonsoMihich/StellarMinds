using CasosDeUso.DTOs.DTOsLogin;
using CasosDeUso.InterfacesCasosDeUso.ICULogin;
using ExcepcionesPropias;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Autenticacion;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ICULogin _cuLogin;
        private readonly ManejadorToken _manejadorToken;

        public LoginController(ICULogin cuLogin, ManejadorToken manejadorToken)
        {
            _cuLogin = cuLogin;
            _manejadorToken = manejadorToken;
        }

        [HttpPost]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]

        public IActionResult Post([FromBody] LoginDTO datos)
        {
            try
            {
                if (datos == null)
                {
                    return BadRequest("Debe ingresar los datos.");
                }

                if (string.IsNullOrEmpty(datos.NombreUsuario))
                {
                    return BadRequest("El nombre de usuario no puede estar vacio.");
                }

                if (string.IsNullOrEmpty(datos.Contrasenia))
                {
                    return BadRequest("La contraseña no puede estar vacia.");
                }

                LoginRespuestaDTO respuesta = _cuLogin.Ejecutar(datos);

                if (respuesta == null)
                {
                    return Unauthorized("Usuario o contraseña incorrectos.");
                }

                respuesta.Token = _manejadorToken.CrearToken(respuesta);

                return Ok(respuesta);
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