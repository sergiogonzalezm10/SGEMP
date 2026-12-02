using Ejercicio2Unidad7.Models;
using Ejercicio2Unidad7.Models.Data;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Ejercicio2Unidad7.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            DateTime hora = DateTime.Now;
            ViewBag.Fecha = DateTime.Now.ToShortDateString();
            return View();
        }

        public IActionResult listadoPersonas()
        {
            return View(clsPersonaRepository.ObtenerPersonas());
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
