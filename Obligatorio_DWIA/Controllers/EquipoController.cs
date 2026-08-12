using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Obligatorio_DWIA.Models.DTOs.DTOsEquipo;
using System.Net.Http.Headers;


namespace Obligatorio_DWIA.Controllers
{
    public class EquipoController : Controller
    {
        private string url = "";

        public EquipoController(IConfiguration configuration)
        {
            url = configuration.GetValue<string>("urlBase") + "Equipo";
        }

        // GET: Equipo/Index
        public IActionResult Index()
        {
            IEnumerable<DTOListadoEquipo> equipos = new List<DTOListadoEquipo>();

            try
            {
                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> tarea = client.GetAsync(url);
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
                    string detalle = datos.Result;
                    ViewBag.Error = $"La API respondió {(int)respuesta.StatusCode} ({respuesta.StatusCode})" +
                                    (string.IsNullOrWhiteSpace(detalle) ? "." : $": {detalle}");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"No se pudo comunicar con la API local. {ex.Message}";
            }

            return View(equipos);
        }

        // GET: Equipo/Details/5
        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                DTOListadoEquipo equipo = ObtenerEquipoPorId(id);

                return View(equipo);
            }
            catch (Exception e)
            {
                TempData["Error"] = e.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // ALTAS

        [HttpGet]
        public IActionResult AltaTelescopio()
        {
            return View(new DTOAltaTelescopio());
        }

        [HttpPost]
        public IActionResult AltaTelescopio(DTOAltaTelescopio dto)
        {
            try
            {
                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> datosAEnviar = client.PostAsJsonAsync(url + "/telescopio", dto);
                datosAEnviar.Wait();

                HttpResponseMessage respuesta = datosAEnviar.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Telescopio creado correctamente";
                    return RedirectToAction(nameof(Index));
                }

                HttpContent contenido = respuesta.Content;
                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();
                ViewBag.Error = datos.Result;

                return View(dto);
            }
            catch (Exception)
            {
                ViewBag.Error = "Error al comunicarse con la API";
                return View(dto);
            }
        }

        [HttpGet]
        public IActionResult AltaMontura()
        {
            return View(new DTOAltaMontura());
        }

        [HttpPost]
        public IActionResult AltaMontura(DTOAltaMontura dto)
        {
            try
            {
                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> datosAEnviar = client.PostAsJsonAsync(url + "/montura", dto);
                datosAEnviar.Wait();

                HttpResponseMessage respuesta = datosAEnviar.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Montura creada correctamente";
                    return RedirectToAction(nameof(Index));
                }

                HttpContent contenido = respuesta.Content;
                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();
                ViewBag.Error = datos.Result;

                return View(dto);
            }
            catch (Exception)
            {
                ViewBag.Error = "Error al comunicarse con la API";
                return View(dto);
            }
        }

        [HttpGet]
        public IActionResult AltaCamara()
        {
            return View(new DTOAltaCamara());
        }

        [HttpPost]
        public IActionResult AltaCamara(DTOAltaCamara dto)
        {
            try
            {
                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> datosAEnviar = client.PostAsJsonAsync(url + "/camara", dto);
                datosAEnviar.Wait();

                HttpResponseMessage respuesta = datosAEnviar.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Cámara creada correctamente";
                    return RedirectToAction(nameof(Index));
                }

                HttpContent contenido = respuesta.Content;
                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();
                ViewBag.Error = datos.Result;

                return View(dto);
            }
            catch (Exception)
            {
                ViewBag.Error = "Error al comunicarse con la API";
                return View(dto);
            }
        }

        [HttpGet]
        public IActionResult AltaOcular()
        {
            return View(new DTOAltaOcular());
        }

        [HttpPost]
        public IActionResult AltaOcular(DTOAltaOcular dto)
        {
            try
            {
                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> datosAEnviar = client.PostAsJsonAsync(url + "/ocular", dto);
                datosAEnviar.Wait();

                HttpResponseMessage respuesta = datosAEnviar.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Ocular creado correctamente";
                    return RedirectToAction(nameof(Index));
                }

                HttpContent contenido = respuesta.Content;
                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();
                ViewBag.Error = datos.Result;

                return View(dto);
            }
            catch (Exception)
            {
                ViewBag.Error = "Error al comunicarse con la API";
                return View(dto);
            }
        }

        // EDITAR TELESCOPIO

        [HttpGet]
        public IActionResult EditarTelescopio(int id)
        {
            try
            {
                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> tarea = client.GetAsync(url + "/telescopio/" + id);
                tarea.Wait();

                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    HttpContent contenido = respuesta.Content;

                    Task<string> datos = contenido.ReadAsStringAsync();
                    datos.Wait();

                    string resultado = datos.Result;

                    DTOEditarTelescopio dto = JsonConvert.DeserializeObject<DTOEditarTelescopio>(resultado);

                    return View(dto);
                }

                HttpContent contenidoError = respuesta.Content;

                Task<string> datosError = contenidoError.ReadAsStringAsync();
                datosError.Wait();

                TempData["Error"] = datosError.Result;

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["Error"] = "Error al comunicarse con la API";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public IActionResult EditarTelescopio(DTOEditarTelescopio dto)
        {
            try
            {
                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> datosAEnviar = client.PutAsJsonAsync(url + "/telescopio/" + dto.Id, dto);
                datosAEnviar.Wait();

                HttpResponseMessage respuesta = datosAEnviar.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Telescopio editado correctamente";
                    return RedirectToAction(nameof(Index));
                }

                HttpContent contenido = respuesta.Content;
                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();
                ViewBag.Error = datos.Result;

                return View(dto);
            }
            catch (Exception)
            {
                ViewBag.Error = "Error al comunicarse con la API";
                return View(dto);
            }
        }

        // EDITAR MONTURA

        [HttpGet]
        public IActionResult EditarMontura(int id)
        {
            try
            {
                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> tarea = client.GetAsync(url + "/montura/" + id);
                tarea.Wait();

                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    HttpContent contenido = respuesta.Content;

                    Task<string> datos = contenido.ReadAsStringAsync();
                    datos.Wait();

                    string resultado = datos.Result;

                    DTOEditarMontura dto = JsonConvert.DeserializeObject<DTOEditarMontura>(resultado);

                    return View(dto);
                }

                HttpContent contenidoError = respuesta.Content;

                Task<string> datosError = contenidoError.ReadAsStringAsync();
                datosError.Wait();

                TempData["Error"] = datosError.Result;

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["Error"] = "Error al comunicarse con la API";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public IActionResult EditarMontura(DTOEditarMontura dto)
        {
            try
            {
                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> datosAEnviar = client.PutAsJsonAsync(url + "/montura/" + dto.Id, dto);
                datosAEnviar.Wait();

                HttpResponseMessage respuesta = datosAEnviar.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Montura editada correctamente";
                    return RedirectToAction(nameof(Index));
                }

                HttpContent contenido = respuesta.Content;
                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();
                ViewBag.Error = datos.Result;

                return View(dto);
            }
            catch (Exception)
            {
                ViewBag.Error = "Error al comunicarse con la API";
                return View(dto);
            }
        }

        // EDITAR CÁMARA

        [HttpGet]
        public IActionResult EditarCamara(int id)
        {
            try
            {
                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> tarea = client.GetAsync(url + "/camara/" + id);
                tarea.Wait();

                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    HttpContent contenido = respuesta.Content;

                    Task<string> datos = contenido.ReadAsStringAsync();
                    datos.Wait();

                    string resultado = datos.Result;

                    DTOEditarCamara dto = JsonConvert.DeserializeObject<DTOEditarCamara>(resultado);

                    return View(dto);
                }

                HttpContent contenidoError = respuesta.Content;

                Task<string> datosError = contenidoError.ReadAsStringAsync();
                datosError.Wait();

                TempData["Error"] = datosError.Result;

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["Error"] = "Error al comunicarse con la API";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public IActionResult EditarCamara(DTOEditarCamara dto)
        {
            try
            {
                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> datosAEnviar = client.PutAsJsonAsync(url + "/camara/" + dto.Id, dto);
                datosAEnviar.Wait();

                HttpResponseMessage respuesta = datosAEnviar.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Cámara editada correctamente";
                    return RedirectToAction(nameof(Index));
                }

                HttpContent contenido = respuesta.Content;
                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();
                ViewBag.Error = datos.Result;

                return View(dto);
            }
            catch (Exception)
            {
                ViewBag.Error = "Error al comunicarse con la API";
                return View(dto);
            }
        }

        // EDITAR OCULAR

        [HttpGet]
        public IActionResult EditarOcular(int id)
        {
            try
            {
                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> tarea = client.GetAsync(url + "/ocular/" + id);
                tarea.Wait();

                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    HttpContent contenido = respuesta.Content;

                    Task<string> datos = contenido.ReadAsStringAsync();
                    datos.Wait();

                    string resultado = datos.Result;

                    DTOEditarOcular dto = JsonConvert.DeserializeObject<DTOEditarOcular>(resultado);

                    return View(dto);
                }

                HttpContent contenidoError = respuesta.Content;

                Task<string> datosError = contenidoError.ReadAsStringAsync();
                datosError.Wait();

                TempData["Error"] = datosError.Result;

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["Error"] = "Error al comunicarse con la API";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public IActionResult EditarOcular(DTOEditarOcular dto)
        {
            try
            {
                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> datosAEnviar = client.PutAsJsonAsync(url + "/ocular/" + dto.Id, dto);
                datosAEnviar.Wait();

                HttpResponseMessage respuesta = datosAEnviar.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Ocular editado correctamente";
                    return RedirectToAction(nameof(Index));
                }

                HttpContent contenido = respuesta.Content;
                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();
                ViewBag.Error = datos.Result;

                return View(dto);
            }
            catch (Exception)
            {
                ViewBag.Error = "Error al comunicarse con la API";
                return View(dto);
            }
        }

        // BAJA

        [HttpGet]
        public IActionResult Baja(int id)
        {
            try
            {
                DTOListadoEquipo equipo = ObtenerEquipoPorId(id);

                return View(equipo);
            }
            catch (Exception e)
            {
                TempData["Error"] = e.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ActionName("Baja")]
        public IActionResult BajaConfirmada(int id)
        {
            try
            {
                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> tarea = client.DeleteAsync(url + "/" + id);
                tarea.Wait();

                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Equipo eliminado correctamente";
                }
                else
                {
                    HttpContent contenido = respuesta.Content;

                    Task<string> datos = contenido.ReadAsStringAsync();
                    datos.Wait();

                    TempData["Error"] = datos.Result;
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["Error"] = "Error al comunicarse con la API";
                return RedirectToAction(nameof(Index));
            }
        }

        // MÉTODOS AUXILIARES

        private DTOListadoEquipo ObtenerEquipoPorId(int id)
        {
            HttpClient client = new HttpClient();

            string token = HttpContext.Session.GetString("token");

            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Debe iniciar sesion nuevamente");
            }

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            Task<HttpResponseMessage> tarea = client.GetAsync(url + "/" + id);
            tarea.Wait();

            HttpResponseMessage respuesta = tarea.Result;

            if (!respuesta.IsSuccessStatusCode)
            {
                HttpContent contenidoError = respuesta.Content;

                Task<string> datosError = contenidoError.ReadAsStringAsync();
                datosError.Wait();

                string mensajeError = datosError.Result;

                if (string.IsNullOrWhiteSpace(mensajeError))
                {
                    mensajeError = "Hubo un error al obtener el equipo";
                }

                throw new Exception(mensajeError);
            }

            HttpContent contenido = respuesta.Content;

            Task<string> datos = contenido.ReadAsStringAsync();
            datos.Wait();

            string resultado = datos.Result;

            DTOListadoEquipo equipo = JsonConvert.DeserializeObject<DTOListadoEquipo>(resultado);

            return equipo;
        }
    }
}