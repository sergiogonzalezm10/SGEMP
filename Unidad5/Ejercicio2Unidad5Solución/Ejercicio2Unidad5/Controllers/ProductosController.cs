using Microsoft.AspNetCore.Mvc;

namespace Ejercicio2Unidad5.Controllers
{
    public class ProductosController : Controller
    {
        public IActionResult Index()
        {
            return View("ListadoProductos");
        }
    }
}
