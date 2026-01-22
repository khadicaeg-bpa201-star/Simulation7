using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimulationDay7.DAL;
using SimulationDay7.Models;

namespace SimulationDay7.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TeamController : Controller
    {
        private readonly AppDbContext _context;
        public TeamController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<Teams> Team = await _context.Team.ToListAsync();
            return View(Team);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {

            return View();  
        }
    }
}
