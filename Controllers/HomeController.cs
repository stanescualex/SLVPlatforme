using Microsoft.AspNetCore.Mvc;

namespace MyApp.Controllers
{
    public class HomeController : Controller
    {
        // Această metodă va returna o pagină HTML (View)
        public IActionResult Index()
        {
            return View();  // Va căuta fișierul Index.cshtml în folderul Views/Home
        }

        // O altă pagină, de exemplu: About
        public IActionResult About()
        {
            return View();
        }
    }
}