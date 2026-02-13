using Microsoft.AspNetCore.Mvc;

namespace CodeFirstMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
