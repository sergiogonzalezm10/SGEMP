using Ejercicio3Unidad7.Models;
using Ejercicio3Unidad7.Models.Data;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Ejercicio3Unidad7.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Fecha = DateTime.Now.ToShortDateString();
            return View();
        }

        public IActionResult ListadoPersonas()
        {
            return View(clsPersonaRepository.ObtenerPersonas());
        }

        public IActionResult TerceraPersona()
        {
            return View(clsPersonaRepository.ObtenerPersona(2));
        }

        public IActionResult Details(int id)
        {

            Persona persona = new Persona
            {
                Nombre = "Sergio",
                Apellidos = "González",
                Edad = 19
            };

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
