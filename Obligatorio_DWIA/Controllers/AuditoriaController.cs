using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Obligatorio_DWIA.Models.DTOs.DTOsAuditoria;
using Obligatorio_DWIA.Models.DTOs.DTOsUsuario;
using System.Net.Http.Headers;

namespace Obligatorio_DWIA.Controllers
{
    public class AuditoriaController : Controller
    {
        private string urlAuditoria = "";
        private string urlUsuario = "";
        public AuditoriaController(IConfiguration configuration)
        {
            urlAuditoria = configuration.GetValue<string>("urlBase") + "Auditoria";
            urlUsuario = configuration.GetValue<string>("urlBase") + "Usuario";
        }

        [HttpGet]
        public IActionResult Index(int coordinadorId = 0)
        {
            try
            {
                ViewBag.Coordinadores = ObtenerCoordinadores();
                ViewBag.CoordinadorId = coordinadorId;

                IEnumerable<DTOListadoPrestamoAuditoria> prestamos = ObtenerPrestamosAuditables(coordinadorId);

                if (prestamos == null || !prestamos.Any())
                {
                    ViewBag.Mensaje = "No existen préstamos auditados para el filtro seleccionado.";
                }

                return View(prestamos);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.CoordinadorId = coordinadorId;
                ViewBag.Coordinadores = new List<DTOListadoUsuario>();

                return View(new List<DTOListadoPrestamoAuditoria>());
            }
        }


        private IEnumerable<DTOListadoUsuario> ObtenerCoordinadores()
        {
            IEnumerable<DTOListadoUsuario> coordinadores = new List<DTOListadoUsuario>();

            HttpClient client = new HttpClient();

            string token = HttpContext.Session.GetString("token");

            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Debe iniciar sesion nuevamente");
            }

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            Task<HttpResponseMessage> tarea = client.GetAsync(urlUsuario + "/coordinadores");
            tarea.Wait();

            HttpResponseMessage respuesta = tarea.Result;

            if (respuesta.IsSuccessStatusCode)
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string resultado = datos.Result;

                coordinadores = JsonConvert.DeserializeObject<IEnumerable<DTOListadoUsuario>>(resultado);
            }
            else
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string mensaje = datos.Result;

                if (string.IsNullOrWhiteSpace(mensaje))
                {
                    mensaje = "No se pudieron cargar los coordinadores. Verifique que haya iniciado sesión como administrador.";
                }

                throw new Exception(mensaje);
            }

            return coordinadores;
        }

        [HttpGet]
        public IActionResult DetallePrestamo(int id)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["Error"] = "El préstamo no es válido";
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.PrestamoId = id;

                IEnumerable<DTODetalleAuditoria> auditorias = ObtenerAuditoriasPorPrestamo(id);

                if (auditorias == null || !auditorias.Any())
                {
                    ViewBag.Mensaje = "No existen auditorías para el préstamo seleccionado.";
                }

                return View(auditorias);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.PrestamoId = id;

                return View(new List<DTODetalleAuditoria>());
            }
        }

        private IEnumerable<DTOListadoPrestamoAuditoria> ObtenerPrestamosAuditables(int coordinadorId)
        {
            IEnumerable<DTOListadoPrestamoAuditoria> prestamos = new List<DTOListadoPrestamoAuditoria>();

            HttpClient client = new HttpClient();

            string token = HttpContext.Session.GetString("token");

            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Debe iniciar sesion nuevamente");
            }

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = urlAuditoria + "/prestamos";

            if (coordinadorId > 0)
            {
                url += "?coordinadorId=" + coordinadorId;
            }

            Task<HttpResponseMessage> tarea = client.GetAsync(url);
            tarea.Wait();

            HttpResponseMessage respuesta = tarea.Result;

            if (respuesta.IsSuccessStatusCode)
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string resultado = datos.Result;

                prestamos = JsonConvert.DeserializeObject<IEnumerable<DTOListadoPrestamoAuditoria>>(resultado);
            }
            else
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string mensaje = datos.Result;

                if (string.IsNullOrWhiteSpace(mensaje))
                {
                    mensaje = "No se pudieron cargar los préstamos auditados. Verifique que haya iniciado sesión como administrador.";
                }

                throw new Exception(mensaje);
            }

            return prestamos;
        }

        private IEnumerable<DTODetalleAuditoria> ObtenerAuditoriasPorPrestamo(int prestamoId)
        {
            IEnumerable<DTODetalleAuditoria> auditorias = new List<DTODetalleAuditoria>();

            HttpClient client = new HttpClient();

            string token = HttpContext.Session.GetString("token");

            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Debe iniciar sesion nuevamente");
            }

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            Task<HttpResponseMessage> tarea = client.GetAsync(urlAuditoria + "/prestamo/" + prestamoId);
            tarea.Wait();

            HttpResponseMessage respuesta = tarea.Result;

            if (respuesta.IsSuccessStatusCode)
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string resultado = datos.Result;

                auditorias = JsonConvert.DeserializeObject<IEnumerable<DTODetalleAuditoria>>(resultado);
            }
            else
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string mensaje = datos.Result;

                if (string.IsNullOrWhiteSpace(mensaje))
                {
                    mensaje = "No se pudo cargar el detalle de auditoría. Verifique que haya iniciado sesión como administrador.";
                }

                throw new Exception(mensaje);
            }

            return auditorias;
        }
    }
}