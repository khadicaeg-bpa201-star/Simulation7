using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SimulationDay7.Models;
using SimulationDay7.ViewModels;
using System.Threading.Tasks;

namespace SimulationDay7.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterVm registerVm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            AppUser user = new AppUser()
            {
                Name = registerVm.Name,
                Email = registerVm.Email,
                UserName = registerVm.UserName,
            };


            IdentityResult result=await _userManager.CreateAsync(user, registerVm.Password);

            return View();
        }
    }
}
