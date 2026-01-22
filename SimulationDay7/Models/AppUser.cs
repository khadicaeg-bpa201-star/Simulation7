using Microsoft.AspNetCore.Identity;

namespace SimulationDay7.Models
{
    public class AppUser:IdentityUser
    {
        public string Name { get; set; }
        public string UserName { get; set; }
    }
}
