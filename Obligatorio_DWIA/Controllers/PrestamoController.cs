using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Obligatorio_DWIA.Models.DTOs.DTOsEquipo;
using Obligatorio_DWIA.Models.DTOs.DTOsPrestamo;
using Obligatorio_DWIA.Models.DTOs.DTOsUsuario;
using System.Net.Http.Headers;

namespace Obligatorio_DWIA.Controllers
{
    public class PrestamoController : Controller
    {
        private string urlPrestamo = "";
        private string urlEquipo = "";
        private string urlUsuario = "";

        public PrestamoController(IConfiguration configuration)
        {
            // Endpoint prestamo
            urlPrestamo = configuration.GetValue<string>("urlBase") + "Prestamo";

            // Endpoint Equipos
            urlEquipo = configuration.GetValue<string>("urlBase") + "Equipo";

            // Endpoint Usuarios
            urlUsuario = configuration.GetValue<string>("urlBase") + "Usuario";
        }

        [HttpGet]
        public IActionResult Alta()
        {
            DTOAltaPrestamo dto = new DTOAltaPrestamo();

            dto.FechaInicio = DateTime.Today;
            dto.FechaFin = DateTime.Today.AddDays(1);

            try
            {
                CargarViewBags();

                return View(dto);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;

                ViewBag.Socios = new List<DTOListadoUsuario>();
                ViewBag.Telescopios = new List<DTOListadoEquipo>();
                ViewBag.Monturas = new List<DTOListadoEquipo>();
                ViewBag.Camaras = new List<DTOListadoEquipo>();
                ViewBag.Oculares = new List<DTOListadoEquipo>();

                return View(dto);
            }
        }

        [HttpPost]
        public IActionResult Alta(DTOAltaPrestamo dto, int telescopioId, int monturaId, int? camaraId, int? ocularId) // Puede o no incluir camara u ocular
        {
            try
            {
                dto.EquiposIds = new List<int>();

                // Agrego telescopio
                if (telescopioId > 0)
                {
                    dto.EquiposIds.Add(telescopioId);
                }

                // Agrego montura
                if (monturaId > 0)
                {
                    dto.EquiposIds.Add(monturaId);
                }

                // Agrego camara
                if (camaraId != null && camaraId > 0)
                {
                    dto.EquiposIds.Add(camaraId.Value);
                }

                // Agrego ocular
                if (ocularId != null && ocularId > 0)
                {
                    dto.EquiposIds.Add(ocularId.Value);
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.Error = "Revise los datos ingresados";
                    CargarViewBags();
                    return View(dto);
                }

                // Obtengo el coordinador logueado desde la sesión
                int? coordinadorId = HttpContext.Session.GetInt32("usuarioId");

                if (coordinadorId == null)
                {
                    TempData["Error"] = "Debe iniciar sesión nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                dto.CoordinadorId = coordinadorId.Value;

                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> datosAEnviar = client.PostAsJsonAsync(urlPrestamo, dto);
                datosAEnviar.Wait();
                HttpResponseMessage respuesta = datosAEnviar.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Préstamo creado correctamente";
                    return RedirectToAction(nameof(Alta));
                }

                HttpContent contenido = respuesta.Content;
                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();
                ViewBag.Error = datos.Result;

                CargarViewBags(); // Cargo los selects

                return View(dto);
            }
            catch (Exception)
            {
                ViewBag.Error = "Error al comunicarse con la API";
                CargarViewBags();

                return View(dto);
            }
        }

        private void CargarViewBags()
        {
            IEnumerable<DTOListadoEquipo> equipos = ObtenerEquipos();

            ViewBag.Socios = ObtenerSocios();
            ViewBag.UrlEquipo = urlEquipo;

            ViewBag.Telescopios = equipos.Where(e => e.TipoEquipo == "Telescopio").ToList();
            ViewBag.Monturas = equipos.Where(e => e.TipoEquipo == "Montura").ToList();
            ViewBag.Camaras = equipos.Where(e => e.TipoEquipo == "Camara").ToList();
            ViewBag.Oculares = equipos.Where(e => e.TipoEquipo == "Ocular").ToList();
        }

        private IEnumerable<DTOListadoEquipo> ObtenerEquipos()
        {
            IEnumerable<DTOListadoEquipo> equipos = new List<DTOListadoEquipo>();

            HttpClient client = new HttpClient();

            string token = HttpContext.Session.GetString("token");

            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Debe iniciar sesion nuevamente");
            }

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            Task<HttpResponseMessage> tarea = client.GetAsync(urlEquipo);
            tarea.Wait();

            HttpResponseMessage respuesta = tarea.Result;

            if (respuesta.IsSuccessStatusCode)
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string resultado = datos.Result;

                equipos = JsonConvert.DeserializeObject<IEnumerable<DTOListadoEquipo>>(resultado);
            }
            else
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string mensaje = datos.Result;

                if (string.IsNullOrWhiteSpace(mensaje))
                {
                    mensaje = "No se pudieron cargar los equipos. Verifique que haya iniciado sesión y tenga permisos.";
                }

                throw new Exception(mensaje);
            }

            return equipos;
        }

        private IEnumerable<DTOListadoUsuario> ObtenerSocios()
        {
            IEnumerable<DTOListadoUsuario> socios = new List<DTOListadoUsuario>();

            HttpClient client = new HttpClient();

            string token = HttpContext.Session.GetString("token");

            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Debe iniciar sesion nuevamente");
            }

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            Task<HttpResponseMessage> tarea = client.GetAsync(urlUsuario + "/socios");
            tarea.Wait();

            HttpResponseMessage respuesta = tarea.Result;

            if (respuesta.IsSuccessStatusCode)
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string resultado = datos.Result;

                socios = JsonConvert.DeserializeObject<IEnumerable<DTOListadoUsuario>>(resultado);
            }
            else
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string mensaje = datos.Result;

                if (string.IsNullOrWhiteSpace(mensaje))
                {
                    mensaje = "No se pudieron cargar los socios. Verifique que haya iniciado sesión como coordinador.";
                }

                throw new Exception(mensaje);
            }

            return socios;
        }


        //Devolucion

        [HttpGet]
        public IActionResult Devolucion(int usuarioId = 0)
        {
            try
            {
                ViewBag.Socios = ObtenerSocios();
                ViewBag.UsuarioId = usuarioId;

                if (usuarioId > 0)
                {
                    ViewBag.Prestamos = ObtenerPrestamosEnPrestamo(usuarioId);
                }
                else
                {
                    ViewBag.Prestamos = new List<DTOListadoPrestamo>();
                }

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Socios = new List<DTOListadoUsuario>();
                ViewBag.Prestamos = new List<DTOListadoPrestamo>();
                ViewBag.UsuarioId = usuarioId;

                return View();
            }
        }

        [HttpPost]
        public IActionResult Devolver(int id, int usuarioId)
        {
            try
            {
                int? coordinadorId = HttpContext.Session.GetInt32("usuarioId");

                if (coordinadorId == null)
                {
                    TempData["Error"] = "Debe iniciar sesión nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> tarea = client.PutAsJsonAsync(urlPrestamo + "/" + id + "/devolver",coordinadorId.Value);

                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Devolucion exitosa";
                    return RedirectToAction(nameof(Devolucion), new { usuarioId = usuarioId });
                }

                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                TempData["Error"] = datos.Result;

                return RedirectToAction(nameof(Devolucion), new { usuarioId = usuarioId });

            }
            catch (Exception)
            {
                TempData["Error"] = "Error al comunicarse con la API";
                return RedirectToAction(nameof(Devolucion), new { usuarioId = usuarioId });
            }
        }

        // Metodo aux par armado de lista

        private IEnumerable<DTOListadoPrestamo> ObtenerPrestamosEnPrestamo(int usuarioId)
        {
            IEnumerable<DTOListadoPrestamo> prestamos = new List<DTOListadoPrestamo>();

            HttpClient client = new HttpClient();

            string token = HttpContext.Session.GetString("token");

            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Debe iniciar sesion nuevamente");
            }

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            Task<HttpResponseMessage> tarea = client.GetAsync(urlPrestamo + "/socio/" + usuarioId + "/en-prestamo");
            tarea.Wait();

            HttpResponseMessage respuesta = tarea.Result;

            if (respuesta.IsSuccessStatusCode)
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string resultado = datos.Result;

                prestamos = JsonConvert.DeserializeObject<IEnumerable<DTOListadoPrestamo>>(resultado);
            }
            else
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string mensaje = datos.Result;

                if (string.IsNullOrWhiteSpace(mensaje))
                {
                    mensaje = "No se pudieron cargar los préstamos del socio. Verifique que haya iniciado sesión como coordinador.";
                }

                throw new Exception(mensaje);
            }

            return prestamos;
        }

        // Prestamos socios por mes y anio

        [HttpGet]
        public IActionResult ListadoPorMes(int mes = 0, int anio = 0)
        {
            try
            {
                int? usuarioId = HttpContext.Session.GetInt32("usuarioId");

                if (usuarioId == null)
                {
                    TempData["Error"] = "Debe iniciar sesión nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                if (mes == 0)
                {
                    mes = DateTime.Today.Month;
                }

                if (anio == 0)
                {
                    anio = DateTime.Today.Year;
                }

                ViewBag.Mes = mes;
                ViewBag.Anio = anio;

                IEnumerable<DTOListadoPrestamoSocio> prestamos = ObtenerPrestamosSocioPorMesAnio(usuarioId.Value, mes, anio);

                if (prestamos == null || !prestamos.Any())
                {
                    ViewBag.Mensaje = "No existen préstamos para el mes y año seleccionados.";
                }

                return View(prestamos);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Mes = mes;
                ViewBag.Anio = anio;

                return View(new List<DTOListadoPrestamoSocio>());
            }
        }

        private IEnumerable<DTOListadoPrestamoSocio> ObtenerPrestamosSocioPorMesAnio(int usuarioId, int mes, int anio)
        {
            IEnumerable<DTOListadoPrestamoSocio> prestamos = new List<DTOListadoPrestamoSocio>();

            HttpClient client = new HttpClient();

            string token = HttpContext.Session.GetString("token");

            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Debe iniciar sesion nuevamente");
            }

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            Task<HttpResponseMessage> tarea = client.GetAsync(urlPrestamo + "/socio/" + usuarioId + "/mes/" + mes + "/anio/" + anio);
            tarea.Wait();

            HttpResponseMessage respuesta = tarea.Result;

            if (respuesta.IsSuccessStatusCode)
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string resultado = datos.Result;

                prestamos = JsonConvert.DeserializeObject<IEnumerable<DTOListadoPrestamoSocio>>(resultado);
            }
            else
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string mensaje = datos.Result;

                if (string.IsNullOrWhiteSpace(mensaje))
                {
                    mensaje = "No se pudieron cargar los préstamos. Verifique que haya iniciado sesión como socio.";
                }

                throw new Exception(mensaje);
            }

            return prestamos;
        }

        //Socios x telescopio
        [HttpGet]
        public IActionResult SociosPorTelescopio(int telescopioId = 0)
        {
            try
            {
                ViewBag.Telescopios = ObtenerTelescopios();
                ViewBag.TelescopioId = telescopioId;

                IEnumerable<DTOListadoSocioTelescopio> socios = new List<DTOListadoSocioTelescopio>();

                if (telescopioId > 0)
                {
                    socios = ObtenerSociosPorTelescopio(telescopioId);

                    if (socios == null || !socios.Any())
                    {
                        ViewBag.Mensaje = "No existen socios asociados al telescopio seleccionado.";
                    }
                }

                return View(socios);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Telescopios = new List<DTOListadoEquipo>();
                ViewBag.TelescopioId = telescopioId;

                return View(new List<DTOListadoSocioTelescopio>());
            }
        }

        private IEnumerable<DTOListadoEquipo> ObtenerTelescopios()
        {
            IEnumerable<DTOListadoEquipo> telescopios = new List<DTOListadoEquipo>();

            HttpClient client = new HttpClient();

            string token = HttpContext.Session.GetString("token");

            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Debe iniciar sesion nuevamente");
            }

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            Task<HttpResponseMessage> tarea = client.GetAsync(urlEquipo);
            tarea.Wait();

            HttpResponseMessage respuesta = tarea.Result;

            if (respuesta.IsSuccessStatusCode)
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string resultado = datos.Result;

                IEnumerable<DTOListadoEquipo> equipos = JsonConvert.DeserializeObject<IEnumerable<DTOListadoEquipo>>(resultado);

                telescopios = equipos.Where(e => e.TipoEquipo == "Telescopio").ToList();
            }
            else
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                throw new Exception(datos.Result);
            }

            return telescopios;
        }

        private IEnumerable<DTOListadoSocioTelescopio> ObtenerSociosPorTelescopio(int telescopioId)
        {
            IEnumerable<DTOListadoSocioTelescopio> socios = new List<DTOListadoSocioTelescopio>();

            HttpClient client = new HttpClient();

            string token = HttpContext.Session.GetString("token");

            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Debe iniciar sesion nuevamente");
            }

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            Task<HttpResponseMessage> tarea = client.GetAsync(urlPrestamo + "/telescopio/" + telescopioId + "/socios");
            tarea.Wait();

            HttpResponseMessage respuesta = tarea.Result;

            if (respuesta.IsSuccessStatusCode)
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string resultado = datos.Result;

                socios = JsonConvert.DeserializeObject<IEnumerable<DTOListadoSocioTelescopio>>(resultado);
            }
            else
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string mensaje = datos.Result;

                if (string.IsNullOrWhiteSpace(mensaje))
                {
                    mensaje = "No se pudieron cargar los socios. Verifique que haya iniciado sesión con permisos.";
                }

                throw new Exception(mensaje);
            }

            return socios;
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["Error"] = "El préstamo no es válido";
                    return RedirectToAction("Index", "Home");
                }

                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> tarea = client.GetAsync(urlPrestamo + "/" + id);

                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    HttpContent contenido = respuesta.Content;

                    Task<string> datos = contenido.ReadAsStringAsync();
                    datos.Wait();

                    string resultado = datos.Result;

                    DTOListadoPrestamo prestamo = JsonConvert.DeserializeObject<DTOListadoPrestamo>(resultado);

                    return View(prestamo);
                }
                else
                {
                    HttpContent contenido = respuesta.Content;

                    Task<string> datos = contenido.ReadAsStringAsync();
                    datos.Wait();

                    TempData["Error"] = datos.Result;

                    return RedirectToAction("Index", "Auditoria");
                }
            }
            catch (Exception)
            {
                TempData["Error"] = "Error al comunicarse con la API";
                return RedirectToAction("Index", "Auditoria");
            }
        }
    }
}