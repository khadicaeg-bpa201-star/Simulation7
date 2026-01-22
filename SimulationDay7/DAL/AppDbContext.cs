using Microsoft.EntityFrameworkCore;
using SimulationDay7.Models;

namespace SimulationDay7.DAL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
       : base(options)
        {
        }
        public DbSet<Teams> Team { get; set; }
    }
}
