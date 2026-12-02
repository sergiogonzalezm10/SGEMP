using Microsoft.AspNetCore.Mvc;

namespace Ejercicio01_MVC_HolaMundo.Controllers
{
    public class PersonasController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
