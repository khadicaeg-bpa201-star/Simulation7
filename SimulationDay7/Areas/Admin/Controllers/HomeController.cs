using Microsoft.AspNetCore.Mvc;

namespace SimulationDay7.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
      
        public IActionResult Index()
        {
            return View();
        }
    }
}
