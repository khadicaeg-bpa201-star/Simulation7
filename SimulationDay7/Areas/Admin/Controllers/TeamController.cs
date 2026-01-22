using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimulationDay7.Areas.Admin.Models;
using SimulationDay7.DAL;
using SimulationDay7.Models;
using SimulationDay7.Utilities.Enums;
using SimulationDay7.Utilities.Extention;
using SimulationDay7.Areas.Admin.Models;

namespace SimulationDay7.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TeamController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public TeamController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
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
        [HttpPost]
        public async Task<IActionResult> Create(CreateVm createVm)
        {
            if (!ModelState.IsValid)
            {
                return View(createVm);
            }
            if (!createVm.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo", "Duzgun formatda fayl secilmeyib");
                return View();
            }
            if (!createVm.Photo.ValidateSize(FileSize.Gb, 8))
            {
                ModelState.AddModelError("Photo", "Duzgun olcude fayl secilmeyib");
                return View();
            }

            Teams teams = new Teams()
            {
                Name = createVm.Name,
                Job = createVm.Job,
                Description = createVm.Description,
                Image = await createVm.Photo.CreateFile(_env.WebRootPath, "assets", "images")
            };
            await _context.Team.AddAsync(teams);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null && id < 1)
            {
                return BadRequest();
            }
            Teams? dbteam = await _context.Team.FirstOrDefaultAsync(t => t.Id == id);
            if (dbteam == null)
            {
                return NotFound();
            }
            dbteam.Image.DeleteFile(_env.WebRootPath, "assets", "images");
            _context.Team.Remove(dbteam);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id == null && id < 1)
            {
                return BadRequest();
            }
            Teams? dbteam = await _context.Team.FirstOrDefaultAsync(t => t.Id == id);
            if (dbteam == null)
            {
                return NotFound();
            }
            UpdateVm  updateVm=new UpdateVm()
            {
                Name=dbteam.Name,
                Description=dbteam.Description,
                Job=dbteam.Job,
                Image=dbteam.Image,
            };
            return View(updateVm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(int? id,UpdateVm updateVm)
        {
            if (id == null && id < 1)
            {
                return BadRequest();
            }
            Teams? dbteam = await _context.Team.FirstOrDefaultAsync(t => t.Id == id);

            if (dbteam == null)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                return View(updateVm);
            }
            if (updateVm.Photo != null)
            {
                if (!updateVm.Photo.ValidateType("image/"))
                {
                    ModelState.AddModelError("Photo", "Duzgun formatda fayl secilmeyib");
                    return View();
                }
                if (!updateVm.Photo.ValidateSize(FileSize.Gb, 8))
                {
                    ModelState.AddModelError("Photo", "Duzgun olcude fayl secilmeyib");
                    return View();
                }
                string fileName = await updateVm.Photo.CreateFile(_env.WebRootPath, "assets", "images");
                dbteam.Image.DeleteFile(_env.WebRootPath, "assets", "images");
                dbteam.Image = fileName;
            }
            dbteam.Name = updateVm.Name;
            dbteam.Description = updateVm.Description;
            dbteam.Job = updateVm.Job;

           
      
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
