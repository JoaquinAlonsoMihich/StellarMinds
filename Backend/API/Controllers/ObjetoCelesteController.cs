
using CasosDeUso.DTOs.DTOsObjetoCeleste;
using CasosDeUso.InterfacesCasosDeUso.ICUObjetosCelestes;
using ExcepcionesPropias;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ObjetoCelesteController : ControllerBase
    {
        private ICUListarObjetosCelestes _cuListarObjetosCelestes;
        private ICUListarRankingObjetosCelestes _cuListarRankingObjetosCelestes;

        public ObjetoCelesteController(ICUListarObjetosCelestes cuListarObjetosCelestes, ICUListarRankingObjetosCelestes cuListarRankingObjetosCelestes)
        {
            _cuListarObjetosCelestes = cuListarObjetosCelestes;
            _cuListarRankingObjetosCelestes = cuListarRankingObjetosCelestes;
        }

        // GET api/ObjetoCeleste
        [Authorize(Roles = "SOCIO")]
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                return Ok(_cuListarObjetosCelestes.Ejecutar());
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

        [Authorize]
        [HttpGet("ranking")]
        public IActionResult GetRanking()
        {
            try
            {
                IEnumerable<DTORankingObjetoCeleste> ranking = _cuListarRankingObjetosCelestes.Ejecutar();

                if (ranking == null || !ranking.Any())
                {
                    return NotFound("No existen objetos celestes observados.");
                }

                return Ok(ranking);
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