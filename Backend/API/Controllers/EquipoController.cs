using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using ExcepcionesPropias;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipoController : ControllerBase
    {
        //Dep Listar:
        private ICUListarEquipos _cuListar;

        //Dep Baja:
        private ICUBajaEquipo _cuBajaEquipo;
        private ICUObtenerEquipo _cuObtenerEquipo;

        //Dep Altas:
        private ICUAltaTelescopio _cuAltaTelescopio;
        private ICUAltaMontura _cuAltaMontura;
        private ICUAltaCamara _cuAltaCamara;
        private ICUAltaOcular _cuAltaOcular;

        //Dep Editar
        private ICUObtenerTelescopio _cuObtenerTelescopio;
        private ICUEditarTelescopio _cuEditarTelescopio;
        private ICUObtenerMontura _cuObtenerMontura;
        private ICUEditarMontura _cuEditarMontura;
        private ICUObtenerCamara _cuObtenerCamara;
        private ICUEditarCamara _cuEditarCamara;
        private ICUObtenerOcular _cuObtenerOcular;
        private ICUEditarOcular _cuEditarOcular;

        public EquipoController(
            ICUListarEquipos cuListar,
            ICUBajaEquipo cuBajaEquipo,
            ICUObtenerEquipo cuObtenerEquipo,

            ICUAltaTelescopio cuAltaTelescopio,
            ICUAltaMontura cuAltaMontura,
            ICUAltaCamara cuAltaCamara,
            ICUAltaOcular cuAltaOcular,

            ICUObtenerTelescopio cuObtenerTelescopio,
            ICUEditarTelescopio cuEditarTelescopio,
            ICUObtenerMontura cuObtenerMontura,
            ICUEditarMontura cuEditarMontura,
            ICUObtenerCamara cuObtenerCamara,
            ICUEditarCamara cuEditarCamara,
            ICUObtenerOcular cuObtenerOcular,
            ICUEditarOcular cuEditarOcular)
        {
            _cuListar = cuListar;
            _cuBajaEquipo = cuBajaEquipo;
            _cuObtenerEquipo = cuObtenerEquipo;

            _cuAltaTelescopio = cuAltaTelescopio;
            _cuAltaMontura = cuAltaMontura;
            _cuAltaCamara = cuAltaCamara;
            _cuAltaOcular = cuAltaOcular;

            _cuObtenerTelescopio = cuObtenerTelescopio;
            _cuEditarTelescopio = cuEditarTelescopio;
            _cuObtenerMontura = cuObtenerMontura;
            _cuEditarMontura = cuEditarMontura;
            _cuObtenerCamara = cuObtenerCamara;
            _cuEditarCamara = cuEditarCamara;
            _cuObtenerOcular = cuObtenerOcular;
            _cuEditarOcular = cuEditarOcular;
        }

        // GET: api/<EquipoController>
        [Authorize(Roles = "ADMINISTRADOR,COORDINADOR")]
        [HttpGet]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
        public IActionResult Get()
        {
            try
            {
                return Ok(_cuListar.Ejecutar());
            }
            catch (Exception)
            {
                return StatusCode(500, "Ocurrio un error inesperado");
            }
        }

        // POST CAMARA api/<EquipoController>
        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpPost("camara")]
        public IActionResult PostCamara([FromBody] DTOAltaCamara dtoAltaCamara)
        {
            try
            {
                int id = _cuAltaCamara.Ejecutar(dtoAltaCamara);
                return StatusCode(201,"Created");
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

        // GET api/Equipo/telescopio/5
        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpGet("telescopio/{id}")]
        public IActionResult GetTelescopio(int id)
        {
            try
            {
                return Ok(_cuObtenerTelescopio.Ejecutar(id));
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
                if (ex.Message.Contains("No se encontró") || ex.Message.Contains("No se encontro"))
                    return NotFound(ex.Message);

                return StatusCode(500, "Error");
            }
        }

        // GET api/Equipo/montura/5
        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpGet("montura/{id}")]
        public IActionResult GetMontura(int id)
        {
            try
            {
                return Ok(_cuObtenerMontura.Ejecutar(id));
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
                if (ex.Message.Contains("No se encontró") || ex.Message.Contains("No se encontro"))
                    return NotFound(ex.Message);

                return StatusCode(500, "Error");
            }
        }

        // GET api/Equipo/camara/5
        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpGet("camara/{id}")]
        public IActionResult GetCamara(int id)
        {
            try
            {
                return Ok(_cuObtenerCamara.Ejecutar(id));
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
                if (ex.Message.Contains("No se encontró") || ex.Message.Contains("No se encontro"))
                    return NotFound(ex.Message);

                return StatusCode(500, "Error");
            }
        }

        // GET api/Equipo/ocular/5
        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpGet("ocular/{id}")]
        public IActionResult GetOcular(int id)
        {
            try
            {
                return Ok(_cuObtenerOcular.Ejecutar(id));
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
                if (ex.Message.Contains("No se encontró") || ex.Message.Contains("No se encontro"))
                    return NotFound(ex.Message);

                return StatusCode(500, "Error");
            }
        }

        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpPost("ocular")]
        public IActionResult PostOcular([FromBody] DTOAltaOcular dtoAltaOcular)
        {
            try
            {
                int id = _cuAltaOcular.Ejecutar(dtoAltaOcular);
                return StatusCode(201,"Created");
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

        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpPost("montura")]
        public IActionResult PostMontura([FromBody] DTOAltaMontura dtoAltaMontura)
        {
            try
            {
                int id = _cuAltaMontura.Ejecutar(dtoAltaMontura);
                return StatusCode(201,"Created");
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

        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpPost("telescopio")]
        public IActionResult PostTelescopio([FromBody] DTOAltaTelescopio dtoAltaTelescopio)
        {
            try
            {
                int id = _cuAltaTelescopio.Ejecutar(dtoAltaTelescopio);
                return StatusCode(201,"Created");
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

        // GET api/<EquipoController>/5
        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpGet("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult Get(int id)
        {
            try
            {
                DTOListadoEquipo dtoListadoEquipo = _cuObtenerEquipo.Ejecutar(id);
                return Ok(dtoListadoEquipo);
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

        // PUT api/Equipo/telescopio/5
        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpPut("telescopio/{id}")]
        public IActionResult PutTelescopio(int id, [FromBody] DTOEditarTelescopio dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest("Debe enviar los datos del telescopio.");
                }

                dto.Id = id;

                _cuEditarTelescopio.Ejecutar(dto);

                return Ok("Telescopio editado correctamente.");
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

        // PUT api/Equipo/montura/5
        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpPut("montura/{id}")]
        public IActionResult PutMontura(int id, [FromBody] DTOEditarMontura dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest("Debe enviar los datos de la montura.");
                }

                dto.Id = id;

                _cuEditarMontura.Ejecutar(dto);

                return Ok("Montura editada correctamente.");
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

        // PUT api/Equipo/camara/5
        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpPut("camara/{id}")]
        public IActionResult PutCamara(int id, [FromBody] DTOEditarCamara dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest("Debe enviar los datos de la cámara.");
                }

                dto.Id = id;

                _cuEditarCamara.Ejecutar(dto);

                return Ok("Cámara editada correctamente.");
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

        // PUT api/Equipo/ocular/5
        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpPut("ocular/{id}")]
        public IActionResult PutOcular(int id, [FromBody] DTOEditarOcular dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest("Debe enviar los datos del ocular.");
                }

                dto.Id = id;

                _cuEditarOcular.Ejecutar(dto);

                return Ok("Ocular editado correctamente.");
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

        // DELETE api/Equipo/5
        [Authorize(Roles = "ADMINISTRADOR")]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _cuBajaEquipo.Ejecutar(id);

                return Ok("Equipo eliminado correctamente.");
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
                if (ex.Message.Contains("préstamo") || ex.Message.Contains("prestamo"))
                {
                    return Conflict(ex.Message);
                }

                if (ex.Message.Contains("No se encontró"))
                {
                    return NotFound(ex.Message);
                }

                return BadRequest(ex.Message);
            }
        }

        // Disponibilidad de equipos
        // GET api/Equipo/5/disponibilidad
        [HttpGet("{id}/disponibilidad")]
        public IActionResult GetDisponibilidad(int id)
        {
            try
            {
                DTOListadoEquipo equipo = _cuObtenerEquipo.Ejecutar(id);
                bool disponible = equipo.CantidadDisponible > 0;
                return Ok(disponible);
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
