using Ejercicio4Unidad7.Models;
using Ejercicio4Unidad7.Models.Data;
using Ejercicio4Unidad7.Models.Entities;
using Ejercicio4Unidad7.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Ejercicio4Unidad7.Controllers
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

        public IActionResult EditarPersona()
        {
            Random random = new Random();
            int posicionAleatoria = random.Next(0, clsPersonaRepository.ObtenerCantidadPersonas());
            clsPersona persona = clsPersonaRepository.ObtenerPersona(posicionAleatoria);

            EditarPersonaViewModel viewModel = new()
            {
                Persona = persona
            };
            viewModel.Departamentos.AddRange(clsDepartamentoRepository.ObtenerDepartamentos());

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult EditarPersona(EditarPersonaViewModel viewModel)
        {
            // Este botón no realizará ninguna tarea
            viewModel.Departamentos.AddRange(clsDepartamentoRepository.ObtenerDepartamentos());
            return View(viewModel);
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
