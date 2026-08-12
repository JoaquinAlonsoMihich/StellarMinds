using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Obligatorio_DWIA.Models.DTOs.DTOsObjetoCeleste;
using System.Net.Http.Headers;

namespace Obligatorio_DWIA.Controllers
{
    public class ObjetoCelesteController : Controller
    {
        private string url = "";

        public ObjetoCelesteController(IConfiguration configuration)
        {
            url = configuration.GetValue<string>("urlBase") + "ObjetoCeleste";
        }

        [HttpGet]
        public IActionResult Ranking()
        {
            IEnumerable<DTORankingObjetoCeleste> ranking = new List<DTORankingObjetoCeleste>();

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

                Task<HttpResponseMessage> tarea = client.GetAsync(url + "/ranking");
                tarea.Wait();

                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    HttpContent contenido = respuesta.Content;

                    Task<string> datos = contenido.ReadAsStringAsync();
                    datos.Wait();

                    string resultado = datos.Result;

                    ranking = JsonConvert.DeserializeObject<IEnumerable<DTORankingObjetoCeleste>>(resultado);

                    if (ranking == null || !ranking.Any())
                    {
                        ViewBag.Mensaje = "No existen objetos celestes observados.";
                    }
                }
                else
                {
                    HttpContent contenido = respuesta.Content;

                    Task<string> datos = contenido.ReadAsStringAsync();
                    datos.Wait();

                    string mensaje = datos.Result;

                    if (string.IsNullOrWhiteSpace(mensaje))
                    {
                        mensaje = "No se pudo obtener el ranking de objetos celestes.";
                    }

                    ViewBag.Error = mensaje;
                }
            }
            catch (Exception)
            {
                ViewBag.Error = "Error al comunicarse con la API";
            }

            return View(ranking);
        }
    }
}