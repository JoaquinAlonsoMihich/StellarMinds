using Obligatorio_DWIA.Models.DTOs.DTOsUsuario;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Obligatorio_DWIA.Controllers
{
    public class UsuarioController : Controller
    {
        private string url = "";

        public UsuarioController(IConfiguration configuration)
        {
            url = configuration.GetValue<string>("urlBase") + "Usuario";
        }

        // GET: Usuario/Alta
        public IActionResult Alta()
        {
            string rol = HttpContext.Session.GetString("rol");

            if (rol == null || rol.ToUpper() != "ADMINISTRADOR")
            {
                TempData["Error"] = "No tiene permisos para acceder a esta funcionalidad";
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // POST: Usuario/Alta
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Alta(DTOAltaUsuario dtoUsuario)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.Error = "Revise los datos ingresados";
                    return View(dtoUsuario);
                }

                HttpClient client = new HttpClient();

                string token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Debe iniciar sesion nuevamente";
                    return RedirectToAction("Index", "Login");
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                Task<HttpResponseMessage> datosAEnviar = client.PostAsJsonAsync(url, dtoUsuario);
                datosAEnviar.Wait();

                HttpResponseMessage respuesta = datosAEnviar.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    ViewBag.Exito = "Usuario creado correctamente";
                    return View(new DTOAltaUsuario());
                }

                HttpContent contenido = respuesta.Content;

                Task<string> datos = contenido.ReadAsStringAsync();
                datos.Wait();

                string mensaje = datos.Result;

                ViewBag.Error = mensaje;
                return View(dtoUsuario);
            }
            catch (Exception)
            {
                ViewBag.Error = "Error al comunicarse con la API";
                return View(dtoUsuario);
            }
        }
    }
}