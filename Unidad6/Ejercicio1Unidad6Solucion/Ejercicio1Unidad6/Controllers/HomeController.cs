using Microsoft.AspNetCore.Mvc;

namespace Ejercicio1Unidad6.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
