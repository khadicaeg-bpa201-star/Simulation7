
using SimulationDay7.Models.Base;
namespace SimulationDay7.Models
{
    public class Teams:BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Job {  get; set; }
        public string Image { get; set; }
    }
}
