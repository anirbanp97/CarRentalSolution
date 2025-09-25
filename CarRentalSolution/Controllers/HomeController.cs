using Microsoft.AspNetCore.Mvc;

namespace CarRentalSolution.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
