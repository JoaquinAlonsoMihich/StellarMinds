using Microsoft.AspNetCore.Mvc;
using Obligatorio_DWIA.Models;
using System.Diagnostics;

namespace Obligatorio_DWIA.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            ViewBag.NombreUsuario = HttpContext.Session.GetString("nombreUsuario");
            ViewBag.Rol = HttpContext.Session.GetString("rol");

            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
