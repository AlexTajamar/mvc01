using Microsoft.AspNetCore.Mvc;

namespace PrimerMVC.Controllers
{
    public class PruebaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult PrimeraPagina()
        {
            return View();
        }
    }
}
