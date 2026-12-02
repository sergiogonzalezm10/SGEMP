using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Unidad7RetoSinIA.Models;
using Unidad7RetoSinIA.Models.Data;

namespace Unidad7RetoSinIA.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.FechaActual = DateTime.Now.ToLongDateString();
            ViewBag.TiposHabitacion = ReservaRepository.ObtenerTiposHabitacion();
            return View(ReservaRepository.ObtenerReservas());
        }

        public IActionResult DetallesReserva(int id)
        {
            var reserva = ReservaRepository.ObtenerReservaPorId(id);

            if (reserva == null)
            {
                return NotFound();
            }

            ViewBag.NombreTipoHabitacion = ReservaRepository.ObtenerNombreTipoHabitacion(reserva.TipoHabitacionId);
            return View(reserva);
        }

        public IActionResult EditarReserva(int id)
        {
            var reserva = ReservaRepository.ObtenerReservaPorId(id);

            if (reserva == null)
            {
                return NotFound();
            }

            ViewBag.TiposHabitacion = ReservaRepository.ObtenerTiposHabitacion();
            return View(reserva);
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
