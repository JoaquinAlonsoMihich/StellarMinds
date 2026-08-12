using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Obligatorio_DWIA.Models.DTOs.DTOsObjetoCeleste;
using Obligatorio_DWIA.Models.DTOs.DTOsObservacion;
using Obligatorio_DWIA.Models.DTOs.DTOsPrestamo;
using System.Net.Http.Headers;

namespace Obligatorio_DWIA.Controllers
{
    public class ObservacionController : Controller
    {
        private string urlObservacion = "";
        private string urlObjetoCeleste = "";
        private string urlPrestamo = "";

        public ObservacionController(IConfiguration configuration)
        {
            urlObservacion = configuration.GetValue<string>("urlBase") + "Observacion";
            urlObjetoCeleste = configuration.GetValue<string>("urlBase") + "ObjetoCeleste";
            urlPrestamo = configuration.GetValue<string>("urlBase") + "Prestamo";
        }

        [HttpGet]
        public IActionResult Alta()
        {
            try
            {
                string rol = HttpContext.Session.GetString("rol");

                if (rol == null || rol.ToUpper() != "SOCIO")
                {
                    TempData["Error"] = "No tiene permisos para acceder a esta funcionalidad";
                    return RedirectToAction("Index", "Home");
                }

                int? usuarioId = HttpContext.Session.GetInt32("usuarioId");

                if (usuarioId == null)
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                CargarDatosAlta(usuarioId.Value);

                DTOAltaObservacion dto = new DTOAltaObservacion()
                {
                    UsuarioId = usuarioId.Value,
                    FechaObservacion = DateTime.Now
                };

                return View(dto);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Prestamos = new List<DTOListadoPrestamo>();
                ViewBag.ObjetosCelestes = new List<DTOListadoObjetoCeleste>();

                return View(new DTOAltaObservacion());
            }
        }

        [HttpPost]
        public IActionResult Evaluar(DTOAltaObservacion dto)
        {
            try
            {
                string rol = HttpContext.Session.GetString("rol");

                if (rol == null || rol.ToUpper() != "SOCIO")
                {
                    TempData["Error"] = "No tiene permisos para acceder a esta funcionalidad";
                    return RedirectToAction("Index", "Home");
                }

                int? usuarioId = HttpContext.Session.GetInt32("usuarioId");

                if (usuarioId == null)
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                // Se fuerza el usuario desde sesión.
                dto.UsuarioId = usuarioId.Value;

                if (!ModelState.IsValid)
                {
                    ViewBag.Error = "Revise los datos ingresados";
                    CargarDatosAlta(usuarioId.Value);
                    return View("Alta", dto);
                }

                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> datosAEnviar = client.PostAsJsonAsync(urlObservacion + "/evaluar", dto);
                datosAEnviar.Wait();

                HttpResponseMessage respuesta = datosAEnviar.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    HttpContent contenido = respuesta.Content;

                    Task<string> datos = contenido.ReadAsStringAsync();
                    datos.Wait();

                    string resultado = datos.Result;

                    DTOResultadoEvaluacionObservacion evaluacion =
                        JsonConvert.DeserializeObject<DTOResultadoEvaluacionObservacion>(resultado);

                    CargarDatosAlta(usuarioId.Value);

                    ViewBag.Evaluacion = evaluacion;

                    return View("Alta", dto);
                }
                else
                {
                    HttpContent contenido = respuesta.Content;

                    Task<string> datos = contenido.ReadAsStringAsync();
                    datos.Wait();

                    string mensaje = datos.Result;

                    if (string.IsNullOrWhiteSpace(mensaje))
                    {
                        mensaje = "No se pudo evaluar la observación";
                    }

                    ViewBag.Error = mensaje;

                    CargarDatosAlta(usuarioId.Value);

                    return View("Alta", dto);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;

                int? usuarioId = HttpContext.Session.GetInt32("usuarioId");

                if (usuarioId != null)
                {
                    try
                    {
                        CargarDatosAlta(usuarioId.Value);
                    }
                    catch
                    {
                        ViewBag.Prestamos = new List<DTOListadoPrestamo>();
                        ViewBag.ObjetosCelestes = new List<DTOListadoObjetoCeleste>();
                    }
                }
                else
                {
                    ViewBag.Prestamos = new List<DTOListadoPrestamo>();
                    ViewBag.ObjetosCelestes = new List<DTOListadoObjetoCeleste>();
                }

                return View("Alta", dto);
            }
        }

        [HttpPost]
        public IActionResult Confirmar(DTOConfirmarObservacion dto)
        {
            try
            {
                string rol = HttpContext.Session.GetString("rol");

                if (rol == null || rol.ToUpper() != "SOCIO")
                {
                    TempData["Error"] = "No tiene permisos para acceder a esta funcionalidad";
                    return RedirectToAction("Index", "Home");
                }

                int? usuarioId = HttpContext.Session.GetInt32("usuarioId");

                if (usuarioId == null)
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                // Se fuerza el usuario desde sesión.
                dto.UsuarioId = usuarioId.Value;

                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> datosAEnviar = client.PostAsJsonAsync(urlObservacion, dto);
                datosAEnviar.Wait();

                HttpResponseMessage respuesta = datosAEnviar.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Observación registrada correctamente";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    HttpContent contenido = respuesta.Content;

                    Task<string> datos = contenido.ReadAsStringAsync();
                    datos.Wait();

                    string mensaje = datos.Result;

                    if (string.IsNullOrWhiteSpace(mensaje))
                    {
                        mensaje = "No se pudo registrar la observación";
                    }

                    ViewBag.Error = mensaje;

                    CargarDatosAlta(usuarioId.Value);

                    DTOAltaObservacion dtoAlta = new DTOAltaObservacion()
                    {
                        UsuarioId = dto.UsuarioId,
                        PrestamoId = dto.PrestamoId,
                        ObjetoCelesteId = dto.ObjetoCelesteId,
                        FechaObservacion = dto.FechaObservacion
                    };

                    DTOResultadoEvaluacionObservacion evaluacion = new DTOResultadoEvaluacionObservacion()
                    {
                        UsuarioId = dto.UsuarioId,
                        PrestamoId = dto.PrestamoId,
                        ObjetoCelesteId = dto.ObjetoCelesteId,
                        FechaObservacion = dto.FechaObservacion,
                        Indicador = dto.Indicador,
                        Detalle = dto.Detalle
                    };

                    ViewBag.Evaluacion = evaluacion;

                    return View("Alta", dtoAlta);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;

                int? usuarioId = HttpContext.Session.GetInt32("usuarioId");

                if (usuarioId != null)
                {
                    try
                    {
                        CargarDatosAlta(usuarioId.Value);
                    }
                    catch
                    {
                        ViewBag.Prestamos = new List<DTOListadoPrestamo>();
                        ViewBag.ObjetosCelestes = new List<DTOListadoObjetoCeleste>();
                    }
                }
                else
                {
                    ViewBag.Prestamos = new List<DTOListadoPrestamo>();
                    ViewBag.ObjetosCelestes = new List<DTOListadoObjetoCeleste>();
                }

                DTOAltaObservacion dtoAlta = new DTOAltaObservacion()
                {
                    UsuarioId = dto.UsuarioId,
                    PrestamoId = dto.PrestamoId,
                    ObjetoCelesteId = dto.ObjetoCelesteId,
                    FechaObservacion = dto.FechaObservacion
                };

                DTOResultadoEvaluacionObservacion evaluacion = new DTOResultadoEvaluacionObservacion()
                {
                    UsuarioId = dto.UsuarioId,
                    PrestamoId = dto.PrestamoId,
                    ObjetoCelesteId = dto.ObjetoCelesteId,
                    FechaObservacion = dto.FechaObservacion,
                    Indicador = dto.Indicador,
                    Detalle = dto.Detalle
                };

                ViewBag.Evaluacion = evaluacion;

                return View("Alta", dtoAlta);
            }
        }

        private void CargarDatosAlta(int usuarioId)
        {
            ViewBag.Prestamos = ObtenerPrestamosEnPrestamo(usuarioId);
            ViewBag.ObjetosCelestes = ObtenerObjetosCelestes();
        }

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
                    mensaje = "No se pudieron cargar los préstamos vigentes del socio";
                }

                throw new Exception(mensaje);
            }

            return prestamos;
        }

        private IEnumerable<DTOListadoObjetoCeleste> ObtenerObjetosCelestes()
        {
            IEnumerable<DTOListadoObjetoCeleste> objetos = new List<DTOListadoObjetoCeleste>();

            HttpClient client = new HttpClient();

            string token = HttpContext.Session.GetString("token");

            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Debe iniciar sesion nuevamente");
            }

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            Task<HttpResponseMessage> tarea = client.GetAsync(urlObjetoCeleste);
            tarea.Wait();

            HttpResponseMessage respuesta = tarea.Result;

            if (respuesta.IsSuccessStatusCode)
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string resultado = datos.Result;

                objetos = JsonConvert.DeserializeObject<IEnumerable<DTOListadoObjetoCeleste>>(resultado);
            }
            else
            {
                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string mensaje = datos.Result;

                if (string.IsNullOrWhiteSpace(mensaje))
                {
                    mensaje = "No se pudieron cargar los objetos celestes";
                }

                throw new Exception(mensaje);
            }

            return objetos;
        }
    }
}