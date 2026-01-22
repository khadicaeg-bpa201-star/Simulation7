using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimulationDay7.DAL;
using SimulationDay7.Models;

namespace SimulationDay7.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<Teams> teams = await _context.Team.ToListAsync();
            return View(teams);
        }
    }
}
