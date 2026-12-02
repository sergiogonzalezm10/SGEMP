using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Unidad8EjemploPost.Models;
using Unidad8EjemploPost.Models.Entities;

namespace Unidad8EjemploPost.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Edit()
        {
            Persona myPerson = new Persona();
            myPerson.Id = 1;
            myPerson.Name = "Sergio";
            myPerson.Surname = "Gonzalez";
            myPerson.Age = 19;

            return View(myPerson);

        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
