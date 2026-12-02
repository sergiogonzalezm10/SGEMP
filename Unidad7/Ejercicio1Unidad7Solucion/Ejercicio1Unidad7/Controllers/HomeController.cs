using Ejercicio1Unidad7.Models;
using Ejercicio1Unidad7.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Globalization;

namespace Ejercicio1Unidad7.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            DateTime hora = DateTime.Now;
            ViewData["Saludo"] = hora.Hour < 12
                ? "Buenos días"
                : hora.Hour < 20
                    ? "Buenas tardes"
                    : "Buenas noches";

            ViewBag.Fecha = DateTime.Now.ToShortDateString();

            clsPersona persona = new()
            {
                Nombre = "Sergio",
                Apellidos = "González",
                Edad = 19
            };

            /* Lo de arriba es lo mismo que esto:
            clsPersona persona = new clsPersona();
            persona.Nombre = "Sergio";
            persona.Apellidos = "González";
            persona.Edad = 19;
            */

            return View(persona);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
