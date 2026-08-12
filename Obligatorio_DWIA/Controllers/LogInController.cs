using Obligatorio_DWIA.Models.DTOs.DTOsLogin;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Json;

namespace Obligatorio_DWIA.Controllers
{
    public class LoginController : Controller
    {
        private string url = "";

        public LoginController(IConfiguration configuration)
        {
            url = configuration.GetValue<string>("urlBase") + "Login";
        }

        // GET: Login
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("email") != null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // POST: Login
        [HttpPost]
        public IActionResult Index(LoginDTO datos)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Debe ingresar usuario y contraseña";
                return View(datos);
            }

            try
            {
                HttpClient client = new HttpClient();

                Task<HttpResponseMessage> datosAEnviar = client.PostAsJsonAsync(url, datos);
                datosAEnviar.Wait();

                HttpResponseMessage respuesta = datosAEnviar.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    HttpContent contenido = respuesta.Content;

                    Task<string> datosContenido = contenido.ReadAsStringAsync();
                    datosContenido.Wait();

                    string resultado = datosContenido.Result;

                    LoginRespuestaDTO usuarioEncontrado = JsonConvert.DeserializeObject<LoginRespuestaDTO>(resultado);

                    HttpContext.Session.SetString("email", usuarioEncontrado.Email);
                    HttpContext.Session.SetString("nombreUsuario", usuarioEncontrado.NombreUsuario);
                    HttpContext.Session.SetString("rol", usuarioEncontrado.Rol);
                    HttpContext.Session.SetInt32("usuarioId", usuarioEncontrado.Id);
                    HttpContext.Session.SetString("token", usuarioEncontrado.Token);

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    HttpContent contenido = respuesta.Content;

                    Task<string> datosError = contenido.ReadAsStringAsync();
                    datosError.Wait();

                    string mensaje = datosError.Result;

                    ViewBag.Error = mensaje;
                    return View(datos);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al comunicarse con la API";
                return View(datos);
            }
        }

        // Logout
        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}